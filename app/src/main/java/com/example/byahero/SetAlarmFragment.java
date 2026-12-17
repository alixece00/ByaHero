package com.example.byahero;

import android.content.Context;
import android.content.SharedPreferences;
import android.media.Ringtone;
import android.media.RingtoneManager;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.VibrationEffect;
import android.os.Vibrator;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;

import com.google.android.material.materialswitch.MaterialSwitch;

public class SetAlarmFragment extends Fragment {

    private static final String PREFS_NAME = "byahero_prefs";
    private static final String KEY_ALARM_STOP = "alarm_stop";
    private static final String KEY_ALARM_RADIUS = "alarm_radius";
    private static final String KEY_ALARM_ENABLED = "alarm_enabled";

    private TextView tvStatusBadge, tvActiveStop, tvActiveMeta;
    private TextView chip250, chip500, chip1km, chip2km;
    private EditText etStopInput;
    private MaterialSwitch switchActive, switchSound, switchVibrate;
    private String selectedRadius = "500m";

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater,
                             @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_set_alarm, container, false);

        tvStatusBadge = view.findViewById(R.id.tv_alarm_status_badge);
        tvActiveStop = view.findViewById(R.id.tv_active_alarm_stop);
        tvActiveMeta = view.findViewById(R.id.tv_active_alarm_meta);

        etStopInput = view.findViewById(R.id.et_alarm_stop_input);
        switchActive = view.findViewById(R.id.switch_alarm_active);
        switchSound = view.findViewById(R.id.switch_alarm_sound);
        switchVibrate = view.findViewById(R.id.switch_alarm_vibrate);

        chip250 = view.findViewById(R.id.chip_radius_250);
        chip500 = view.findViewById(R.id.chip_radius_500);
        chip1km = view.findViewById(R.id.chip_radius_1km);
        chip2km = view.findViewById(R.id.chip_radius_2km);
        view.findViewById(R.id.btn_alarm_clear_input).setOnClickListener(v -> etStopInput.setText(""));

        view.findViewById(R.id.btn_alarm_back).setOnClickListener(v -> openTab(R.id.nav_home));

        // Load saved alarm state
        SharedPreferences prefs = requireContext().getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE);
        String savedStop = prefs.getString(KEY_ALARM_STOP, "Pureza LRT Station");
        selectedRadius = prefs.getString(KEY_ALARM_RADIUS, "500m");
        boolean isEnabled = prefs.getBoolean(KEY_ALARM_ENABLED, true);

        tvActiveStop.setText(savedStop);
        switchActive.setChecked(isEnabled);
        updateRadiusChips(selectedRadius);
        refreshActiveBanner(isEnabled);

        chip250.setOnClickListener(v -> {
            selectedRadius = "200m";
            updateRadiusChips(selectedRadius);
        });
        chip500.setOnClickListener(v -> {
            selectedRadius = "500m";
            updateRadiusChips(selectedRadius);
        });
        chip1km.setOnClickListener(v -> {
            selectedRadius = "1km";
            updateRadiusChips(selectedRadius);
        });
        chip2km.setOnClickListener(v -> {
            selectedRadius = "2km";
            updateRadiusChips(selectedRadius);
        });

        switchActive.setOnCheckedChangeListener((buttonView, checked) -> {
            prefs.edit().putBoolean(KEY_ALARM_ENABLED, checked).apply();
            refreshActiveBanner(checked);
        });

        view.findViewById(R.id.btn_save_new_alarm).setOnClickListener(v -> {
            String newStop = etStopInput.getText().toString().trim();
            if (newStop.isEmpty()) {
                Toast.makeText(getContext(), "Enter a drop-off stop first", Toast.LENGTH_SHORT).show();
                return;
            }
            prefs.edit()
                    .putString(KEY_ALARM_STOP, newStop)
                    .putString(KEY_ALARM_RADIUS, selectedRadius)
                    .putBoolean(KEY_ALARM_ENABLED, true)
                    .apply();

            tvActiveStop.setText(newStop);
            switchActive.setChecked(true);
            refreshActiveBanner(true);
            etStopInput.setText("");
            Toast.makeText(getContext(), "Alarm activated for " + newStop, Toast.LENGTH_SHORT).show();
        });

        view.findViewById(R.id.btn_test_alarm).setOnClickListener(v -> triggerTestAlert());

        return view;
    }

    private void refreshActiveBanner(boolean enabled) {
        if (enabled) {
            tvStatusBadge.setText("● ACTIVE ALARM");
            tvStatusBadge.setBackgroundResource(R.drawable.bg_yellow_pill);
            tvStatusBadge.setTextColor(ContextCompat.getColor(requireContext(), R.color.text_dark));
        } else {
            tvStatusBadge.setText("○ PAUSED");
            tvStatusBadge.setBackgroundResource(R.drawable.bg_status_pill);
            tvStatusBadge.setTextColor(ContextCompat.getColor(requireContext(), R.color.byahero_blue));
        }

        String modeText = (switchSound.isChecked() && switchVibrate.isChecked()) ? "Sound & Vibrate"
                : switchSound.isChecked() ? "Sound Only"
                : switchVibrate.isChecked() ? "Vibrate Only"
                : "Silent Notification";

        tvActiveMeta.setText("Alerts " + selectedRadius + " before arrival • " + modeText);
    }

    private void updateRadiusChips(String active) {
        resetChip(chip250);
        resetChip(chip500);
        resetChip(chip1km);
        resetChip(chip2km);

        if ("200m".equals(active) || "250m".equals(active)) selectChip(chip250);
        else if ("1km".equals(active)) selectChip(chip1km);
        else if ("2km".equals(active)) selectChip(chip2km);
        else selectChip(chip500);
    }

    private void resetChip(TextView chip) {
        chip.setBackgroundResource(R.drawable.bg_chip_soft);
        chip.setTextColor(ContextCompat.getColor(requireContext(), R.color.byahero_blue));
    }

    private void selectChip(TextView chip) {
        chip.setBackgroundResource(R.drawable.bg_yellow_pill);
        chip.setTextColor(ContextCompat.getColor(requireContext(), R.color.text_dark));
    }

    private void triggerTestAlert() {
        Toast.makeText(getContext(),
                "Para po! Approaching " + tvActiveStop.getText(),
                Toast.LENGTH_LONG).show();

        if (switchVibrate.isChecked()) {
            Vibrator vibrator = (Vibrator) requireContext().getSystemService(Context.VIBRATOR_SERVICE);
            if (vibrator != null && vibrator.hasVibrator()) {
                if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
                    vibrator.vibrate(VibrationEffect.createOneShot(450, VibrationEffect.DEFAULT_AMPLITUDE));
                } else {
                    vibrator.vibrate(450);
                }
            }
        }

        if (switchSound.isChecked()) {
            try {
                Uri notification = RingtoneManager.getDefaultUri(RingtoneManager.TYPE_NOTIFICATION);
                Ringtone r = RingtoneManager.getRingtone(requireContext(), notification);
                if (r != null) r.play();
            } catch (Exception ignored) {
            }
        }
    }

    private void openTab(int navItemId) {
        if (getActivity() instanceof MainActivity) {
            ((MainActivity) getActivity()).selectTab(navItemId);
        }
    }
}