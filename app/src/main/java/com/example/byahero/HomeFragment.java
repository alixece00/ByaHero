package com.example.byahero;

import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.view.inputmethod.EditorInfo;
import android.widget.EditText;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;

public class HomeFragment extends Fragment {

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater,
                             @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_home, container, false);

        EditText etSearch = view.findViewById(R.id.et_home_search);
        etSearch.setOnEditorActionListener((v, actionId, event) -> {
            if (actionId == EditorInfo.IME_ACTION_SEARCH) {
                String query = etSearch.getText().toString().trim();
                if (!query.isEmpty()) {
                    Toast.makeText(getContext(), "Searching route to: " + query, Toast.LENGTH_SHORT).show();
                }
                openTab(R.id.nav_trip);
                return true;
            }
            return false;
        });

        view.findViewById(R.id.card_home_signboard).setOnClickListener(v -> openTab(R.id.nav_signboard));
        view.findViewById(R.id.card_home_alarm).setOnClickListener(v -> openTab(R.id.nav_alarm));
        view.findViewById(R.id.card_home_plan_trip).setOnClickListener(v -> openTab(R.id.nav_trip));
        view.findViewById(R.id.card_home_saved_routes).setOnClickListener(v -> openTab(R.id.nav_saved));

        view.findViewById(R.id.row_recent_signboard).setOnClickListener(v -> openTab(R.id.nav_signboard));
        view.findViewById(R.id.row_recent_stop).setOnClickListener(v -> openTab(R.id.nav_alarm));

        return view;
    }

    private void openTab(int navItemId) {
        if (getActivity() instanceof MainActivity) {
            ((MainActivity) getActivity()).selectTab(navItemId);
        }
    }
}