package com.example.byahero;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.inputmethod.EditorInfo;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;
import android.content.Context;
import android.content.SharedPreferences;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;

public class PlanTripFragment extends Fragment {

    private EditText etFrom, etTo;
    private TextView tvSummary, tvLeg1Title, tvLeg1Sub;
    private TextView tvLeg2Chip1, tvLeg2Chip2, tvLeg3Chip1, tvLeg3Chip2;

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater,
                             @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_plan_trip, container, false);

        etFrom = view.findViewById(R.id.et_trip_from);
        etTo = view.findViewById(R.id.et_trip_to);

        tvSummary = view.findViewById(R.id.tv_trip_summary);
        tvLeg1Title = view.findViewById(R.id.tv_leg1_title);
        tvLeg1Sub = view.findViewById(R.id.tv_leg1_sub);
        tvLeg2Chip1 = view.findViewById(R.id.tv_leg2_chip1);
        tvLeg2Chip2 = view.findViewById(R.id.tv_leg2_chip2);
        tvLeg3Chip1 = view.findViewById(R.id.tv_leg3_chip1);
        tvLeg3Chip2 = view.findViewById(R.id.tv_leg3_chip2);

        view.findViewById(R.id.btn_trip_back).setOnClickListener(v -> openTab(R.id.nav_home));

        // Swap FROM and TO
        view.findViewById(R.id.btn_swap_locations).setOnClickListener(v -> {
            String temp = etFrom.getText().toString();
            etFrom.setText(etTo.getText().toString());
            etTo.setText(temp);
            updateRoutePreview();
        });

        etTo.setOnEditorActionListener((v, actionId, event) -> {
            if (actionId == EditorInfo.IME_ACTION_SEARCH) {
                updateRoutePreview();
                return true;
            }
            return false;
        });

        view.findViewById(R.id.btn_trip_set_alarm).setOnClickListener(v -> {
            String dest = etTo.getText().toString().trim();
            if (dest.isEmpty()) dest = "Sta. Mesa";
            Toast.makeText(getContext(), "Setting drop-off alarm for " + dest, Toast.LENGTH_SHORT).show();
            openTab(R.id.nav_alarm);
        });

        view.findViewById(R.id.btn_trip_save_route).setOnClickListener(v -> {
            String from = etFrom.getText().toString().trim();
            String to = etTo.getText().toString().trim();
            Toast.makeText(getContext(), "Saved route: " + from + " → " + to, Toast.LENGTH_SHORT).show();
        });

        // Prefill from a saved route (set by SavedRoutesFragment "View")
        SharedPreferences prefs = requireContext().getSharedPreferences("byahero_prefs", Context.MODE_PRIVATE);
        String pendingTo = prefs.getString("trip_to", null);
        if (pendingTo != null) {
            String pendingFrom = prefs.getString("trip_from", "");
            if (!pendingFrom.isEmpty()) etFrom.setText(pendingFrom);
            etTo.setText(pendingTo);
            prefs.edit().remove("trip_from").remove("trip_to").apply();
            updateRoutePreview();
        }

        return view;
    }

    private void updateRoutePreview() {
        String dest = etTo.getText().toString().trim().toLowerCase();
        if (dest.contains("quiapo")) {
            tvSummary.setText("18 min • ₱15.00");
            tvLeg1Title.setText("Walk 2 mins");
            tvLeg1Sub.setText("to Magsaysay Blvd. Loading Area");
            tvLeg2Chip1.setText("QUIAPO");
            tvLeg2Chip2.setText("Legarda");
            tvLeg3Chip1.setText("Quiapo Church");
            tvLeg3Chip2.setText("Raon");
        } else if (dest.contains("cubao")) {
            tvSummary.setText("25 min • ₱20.00");
            tvLeg1Title.setText("Walk 4 mins");
            tvLeg1Sub.setText("to Pureza LRT / Aurora Jeep Stop");
            tvLeg2Chip1.setText("CUBAO");
            tvLeg2Chip2.setText("Stop & Shop");
            tvLeg3Chip1.setText("Araneta Center");
            tvLeg3Chip2.setText("Gateway");
        } else if (dest.contains("divisoria")) {
            tvSummary.setText("28 min • ₱18.00");
            tvLeg1Title.setText("Walk 3 mins");
            tvLeg1Sub.setText("to Recto / Legarda Corner");
            tvLeg2Chip1.setText("DIVISORIA");
            tvLeg2Chip2.setText("Recto");
            tvLeg3Chip1.setText("Tutuban");
            tvLeg3Chip2.setText("168 Mall");
        } else {
            // Default Sta. Mesa route matching Figma
            tvSummary.setText("20 min • ₱28.00");
            tvLeg1Title.setText("Walk 3 mins");
            tvLeg1Sub.setText("to España Boulevard");
            tvLeg2Chip1.setText("Legarda");
            tvLeg2Chip2.setText("Magsaysay Blvd.");
            tvLeg3Chip1.setText("Stop & Shop");
            tvLeg3Chip2.setText("V.Mapa");
        }
    }

    private void openTab(int navItemId) {
        if (getActivity() instanceof MainActivity) {
            ((MainActivity) getActivity()).selectTab(navItemId);
        }
    }
}