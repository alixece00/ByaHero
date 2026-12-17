package com.example.byahero;

import android.content.Context;
import android.graphics.Color;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.inputmethod.EditorInfo;
import android.view.inputmethod.InputMethodManager;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;

import com.google.android.material.button.MaterialButton;

public class StopCheckerFragment extends Fragment {

    private static final String ARG_SIGNBOARD = "arg_signboard";
    private static final String ARG_ROUTE_TITLE = "arg_route_title";
    private static final String ARG_START_STOP = "arg_start_stop";
    private static final String ARG_END_STOP = "arg_end_stop";

    private String signboard = "QUIAPO";
    private String routeTitle = "Cubao → Quiapo";
    private String startStop = "Cubao";
    private String endStop = "Quiapo Church";

    private EditText etStop;
    private TextView tvVerdictPill, tvVerdictVehicles, tvVerdictHeadline, tvVerdictDetails, tvStepUserStop;
    private LinearLayout layoutMiniStepper;
    private MaterialButton btnPrimaryAction;
    private TextView[] chips;
    private boolean currentStopReached = true;

    public static StopCheckerFragment newInstance(String signboard, String routeTitle, String startStop, String endStop) {
        StopCheckerFragment fragment = new StopCheckerFragment();
        Bundle args = new Bundle();
        args.putString(ARG_SIGNBOARD, signboard);
        args.putString(ARG_ROUTE_TITLE, routeTitle);
        args.putString(ARG_START_STOP, startStop);
        args.putString(ARG_END_STOP, endStop);
        fragment.setArguments(args);
        return fragment;
    }

    @Override
    public void onCreate(@Nullable Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        if (getArguments() != null) {
            signboard = getArguments().getString(ARG_SIGNBOARD, "QUIAPO");
            routeTitle = getArguments().getString(ARG_ROUTE_TITLE, "Cubao → Quiapo");
            startStop = getArguments().getString(ARG_START_STOP, "Cubao");
            endStop = getArguments().getString(ARG_END_STOP, "Quiapo Church");
        }
    }

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater,
                             @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_stop_checker, container, false);

        TextView tvBadge = view.findViewById(R.id.tv_checker_signboard_badge);
        TextView tvRoute = view.findViewById(R.id.tv_checker_route_title);
        TextView tvStepStart = view.findViewById(R.id.tv_step_start);
        TextView tvStepEnd = view.findViewById(R.id.tv_step_end);

        tvBadge.setText(signboard);
        tvRoute.setText(routeTitle);
        tvStepStart.setText(startStop);
        tvStepEnd.setText(endStop);

        etStop = view.findViewById(R.id.et_checker_stop);
        tvVerdictPill = view.findViewById(R.id.tv_verdict_pill);
        tvVerdictVehicles = view.findViewById(R.id.tv_verdict_vehicles);
        tvVerdictHeadline = view.findViewById(R.id.tv_verdict_headline);
        tvVerdictDetails = view.findViewById(R.id.tv_verdict_details);
        tvStepUserStop = view.findViewById(R.id.tv_step_user_stop);
        layoutMiniStepper = view.findViewById(R.id.layout_mini_stepper);
        btnPrimaryAction = view.findViewById(R.id.btn_checker_primary_action);

        // Back button returns to Signboard Decoder
        view.findViewById(R.id.btn_checker_back).setOnClickListener(v ->
                getParentFragmentManager().popBackStack());

        // Search triggers
        view.findViewById(R.id.btn_checker_search).setOnClickListener(v ->
                evaluateStop(etStop.getText().toString()));

        etStop.setOnEditorActionListener((v, actionId, event) -> {
            if (actionId == EditorInfo.IME_ACTION_SEARCH) {
                evaluateStop(etStop.getText().toString());
                return true;
            }
            return false;
        });

        // Quick chips
        TextView chipPureza = view.findViewById(R.id.chip_stop_pureza);
        TextView chipLegarda = view.findViewById(R.id.chip_stop_legarda);
        TextView chipRecto = view.findViewById(R.id.chip_stop_recto);
        TextView chipSm = view.findViewById(R.id.chip_stop_sm);
        chips = new TextView[]{chipPureza, chipLegarda, chipRecto, chipSm};

        setupChip(chipPureza, "Pureza LRT Station");
        setupChip(chipLegarda, "Legarda");
        setupChip(chipRecto, "Recto");
        setupChip(chipSm, "SM Sta. Mesa");

        // Primary CTA (Set Alarm if reached, Plan Trip if not reached)
        btnPrimaryAction.setOnClickListener(v -> {
            String stopName = etStop.getText().toString().trim();
            if (stopName.isEmpty()) stopName = "Pureza LRT Station";

            if (currentStopReached) {
                Toast.makeText(getContext(), "Setting drop-off alarm for " + stopName, Toast.LENGTH_SHORT).show();
                openTab(R.id.nav_alarm);
            } else {
                Toast.makeText(getContext(), "Finding routes to " + stopName, Toast.LENGTH_SHORT).show();
                openTab(R.id.nav_alarm);
            }

        });

        // Clear and focus input for another check
        view.findViewById(R.id.btn_checker_another_stop).setOnClickListener(v -> {
            highlightChip(null);
            etStop.setText("");
            etStop.requestFocus();
            InputMethodManager imm = (InputMethodManager) requireContext().getSystemService(Context.INPUT_METHOD_SERVICE);
            if (imm != null) {
                imm.showSoftInput(etStop, InputMethodManager.SHOW_IMPLICIT);
            }
        });

        return view;
    }

    private void setupChip(TextView chip, String fullStopName) {
        chip.setOnClickListener(v -> {
            highlightChip(chip);
            etStop.setText(fullStopName);
            evaluateStop(fullStopName);
        });
    }

    private void highlightChip(@Nullable TextView activeChip) {
        for (TextView chip : chips) {
            if (chip == activeChip) {
                chip.setBackgroundResource(R.drawable.bg_yellow_pill);
                chip.setTextColor(ContextCompat.getColor(requireContext(), R.color.text_dark));
            } else {
                chip.setBackgroundResource(R.drawable.bg_search_box);
                chip.setTextColor(ContextCompat.getColor(requireContext(), R.color.byahero_blue));
            }
        }
    }

    private void evaluateStop(String rawInput) {
        String query = rawInput.trim();
        if (query.isEmpty()) {
            Toast.makeText(getContext(), "Enter a stop or landmark first", Toast.LENGTH_SHORT).show();
            return;
        }

        String lower = query.toLowerCase();
        String sb = signboard.toUpperCase();

        // Corridor stops per signboard (ready to swap with backend API later)
        String corridor = "";
        if (sb.contains("QUIAPO")) {
            corridor = "cubao aurora gateway betty go belmonte gilmore j. ruiz v. mapa stop & shop sm sta. mesa pureza legarda mendiola recto quiapo church raon";
        } else if (sb.contains("CUBAO")) {
            corridor = "divisoria recto legarda mendiola pureza sm sta. mesa stop & shop v. mapa j. ruiz gilmore betty go cubao aurora gateway";
        } else if (sb.contains("RECTO")) {
            corridor = "sta. mesa teresa stop & shop pureza legarda mendiola san sebastian recto isetann";
        } else if (sb.contains("UNITED")) {
            corridor = "monumento blumentritt tayuman bambang doroteo jose carriedo quiapo lawton city hall kalaw united nations un avenue";
        }

        boolean matches = corridor.contains(lower)
                || lower.contains("pureza")
                || lower.contains("legarda")
                || lower.contains("recto")
                || lower.contains("sta. mesa")
                || lower.contains("sta mesa");

        currentStopReached = matches;

        if (matches) {
            tvVerdictPill.setText("✓ Yes, it reaches your stop");
            tvVerdictPill.setBackgroundResource(R.drawable.bg_green_status_pill);
            tvVerdictPill.setTextColor(Color.parseColor("#166534"));

            tvVerdictVehicles.setVisibility(View.VISIBLE);
            tvVerdictHeadline.setText("Drops off at " + query);
            tvVerdictDetails.setText("Along the " + signboard + " corridor • Est. fare ₱13–₱18");

            layoutMiniStepper.setVisibility(View.VISIBLE);
            tvStepUserStop.setText(query);

            btnPrimaryAction.setText("Set Drop-Off Alarm");
            btnPrimaryAction.setBackgroundTintList(ContextCompat.getColorStateList(requireContext(), R.color.byahero_blue));
            btnPrimaryAction.setTextColor(Color.WHITE);
            btnPrimaryAction.setIconResource(android.R.drawable.ic_lock_idle_alarm);
            btnPrimaryAction.setIconTintResource(R.color.white);
        } else {
            tvVerdictPill.setText("✕ Does not reach your stop");
            tvVerdictPill.setBackgroundResource(R.drawable.bg_yellow_pill);
            tvVerdictPill.setTextColor(Color.parseColor("#92400E"));

            tvVerdictVehicles.setVisibility(View.GONE);
            tvVerdictHeadline.setText("No direct drop-off at " + query);
            tvVerdictDetails.setText("Vehicles with the " + signboard + " signboard do not pass " + query + ".");

            layoutMiniStepper.setVisibility(View.GONE);

            btnPrimaryAction.setText("Find Route in Plan a Trip");
            btnPrimaryAction.setBackgroundTintList(ContextCompat.getColorStateList(requireContext(), R.color.byahero_yellow));
            btnPrimaryAction.setTextColor(ContextCompat.getColor(requireContext(), R.color.text_dark));
            btnPrimaryAction.setIconResource(android.R.drawable.ic_menu_directions);
            btnPrimaryAction.setIconTintResource(R.color.text_dark);
        }
    }

    private void openTab(int navItemId) {
        if (getActivity() instanceof MainActivity) {
            ((MainActivity) getActivity()).selectTab(navItemId);
        }
    }
}