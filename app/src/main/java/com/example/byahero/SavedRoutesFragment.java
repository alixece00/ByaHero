package com.example.byahero;

import android.app.AlertDialog;
import android.content.Context;
import android.content.SharedPreferences;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.fragment.app.Fragment;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

public class SavedRoutesFragment extends Fragment {

    private static final String PREFS_NAME = "byahero_prefs";
    private static final String KEY_SAVED_ROUTES = "saved_routes_json";
    private static final String KEY_TRIP_FROM = "trip_from";
    private static final String KEY_TRIP_TO = "trip_to";

    private LinearLayout containerRoutes, layoutEmpty;
    private TextView tvCountBadge;
    private JSONArray routesArray = new JSONArray();

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater,
                             @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {
        View view = inflater.inflate(R.layout.fragment_saved_routes, container, false);

        containerRoutes = view.findViewById(R.id.container_saved_routes);
        layoutEmpty = view.findViewById(R.id.layout_empty_saved);
        tvCountBadge = view.findViewById(R.id.tv_saved_count_badge);

        view.findViewById(R.id.btn_saved_back).setOnClickListener(v -> openTab(R.id.nav_home));
        view.findViewById(R.id.btn_add_saved_route).setOnClickListener(v -> showAddRouteDialog());

        loadRoutes();
        renderRoutes(inflater);

        return view;
    }

    private void loadRoutes() {
        SharedPreferences prefs = requireContext().getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE);
        String raw = prefs.getString(KEY_SAVED_ROUTES, null);

        if (raw == null) {
            routesArray = createDefaultRoutes();
            saveRoutes();
        } else {
            try {
                routesArray = new JSONArray(raw);
            } catch (JSONException e) {
                routesArray = createDefaultRoutes();
            }
        }
    }

    private JSONArray createDefaultRoutes() {
        JSONArray defaults = new JSONArray();
        defaults.put(makeRoute("QUIAPO", "Cubao → Quiapo", "Aurora Blvd → Sta. Mesa → Legarda", "20 min • ₱15.00"));
        defaults.put(makeRoute("STA. MESA", "España → Sta. Mesa", "Legarda → Magsaysay Blvd → V. Mapa", "20 min • ₱28.00"));
        defaults.put(makeRoute("CUBAO", "Divisoria → Cubao", "Recto → Pureza → Aurora Blvd", "25 min • ₱20.00"));
        return defaults;
    }

    private JSONObject makeRoute(String signboard, String title, String corridor, String meta) {
        JSONObject obj = new JSONObject();
        try {
            obj.put("signboard", signboard);
            obj.put("title", title);
            obj.put("corridor", corridor);
            obj.put("meta", meta);
        } catch (JSONException ignored) {
        }
        return obj;
    }

    private void saveRoutes() {
        SharedPreferences prefs = requireContext().getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE);
        prefs.edit().putString(KEY_SAVED_ROUTES, routesArray.toString()).apply();
    }

    /** Splits "A → B" (or "A to B") into {from, to}. If there is no separator, from is empty. */
    private String[] splitRoute(String title) {
        int arrow = title.indexOf("→");
        if (arrow >= 0) {
            return new String[]{
                    title.substring(0, arrow).trim(),
                    title.substring(arrow + 1).trim()
            };
        }
        int to = title.toLowerCase().indexOf(" to ");
        if (to >= 0) {
            return new String[]{
                    title.substring(0, to).trim(),
                    title.substring(to + 4).trim()
            };
        }
        return new String[]{"", title.trim()};
    }

    private void renderRoutes(LayoutInflater inflater) {
        containerRoutes.removeAllViews();
        int count = routesArray.length();
        tvCountBadge.setText(count + " Saved");

        if (count == 0) {
            layoutEmpty.setVisibility(View.VISIBLE);
            return;
        }
        layoutEmpty.setVisibility(View.GONE);

        for (int i = 0; i < count; i++) {
            final int index = i;
            JSONObject item = routesArray.optJSONObject(i);
            if (item == null) continue;

            View card = inflater.inflate(R.layout.item_saved_route, containerRoutes, false);

            TextView tvSignboard = card.findViewById(R.id.tv_item_signboard);
            TextView tvFareTime = card.findViewById(R.id.tv_item_fare_time);
            TextView tvTitle = card.findViewById(R.id.tv_item_route_title);
            TextView tvCorridor = card.findViewById(R.id.tv_item_corridor);

            final String title = item.optString("title", "Saved Route");
            final String[] endpoints = splitRoute(title);

            tvSignboard.setText(item.optString("signboard", "JEEPNEY"));
            tvFareTime.setText(item.optString("meta", "Est. ₱15.00"));
            tvTitle.setText(title.replace(" → ", " to "));

            String corridorRaw = item.optString("corridor", "");
            tvCorridor.setText(corridorRaw.contains("→")
                    ? corridorRaw.substring(corridorRaw.lastIndexOf("→") + 1).trim()
                    : corridorRaw);

            // VIEW -> Plan a Trip (FROM / TO prefilled)
            card.findViewById(R.id.btn_item_open_plan).setOnClickListener(v -> {
                requireContext().getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE)
                        .edit()
                        .putString(KEY_TRIP_FROM, endpoints[0])
                        .putString(KEY_TRIP_TO, endpoints[1])
                        .apply();
                openTab(R.id.nav_trip);
            });

            // SET ALARM -> Alarm screen
            card.findViewById(R.id.btn_item_start_alarm).setOnClickListener(v -> {
                String stopTarget = endpoints[1];
                requireContext().getSharedPreferences(PREFS_NAME, Context.MODE_PRIVATE)
                        .edit()
                        .putString("alarm_stop", stopTarget)
                        .putBoolean("alarm_enabled", true)
                        .apply();
                Toast.makeText(getContext(), "Alarm set for " + stopTarget, Toast.LENGTH_SHORT).show();
                openTab(R.id.nav_alarm);
            });

            // DELETE -> remove and refresh
            card.findViewById(R.id.btn_item_delete).setOnClickListener(v -> {
                routesArray.remove(index);
                saveRoutes();
                renderRoutes(LayoutInflater.from(requireContext()));
                Toast.makeText(getContext(), "Removed " + title, Toast.LENGTH_SHORT).show();
            });

            containerRoutes.addView(card);
        }
    }

    private void showAddRouteDialog() {
        LinearLayout form = new LinearLayout(requireContext());
        form.setOrientation(LinearLayout.VERTICAL);
        int pad = (int) (18 * getResources().getDisplayMetrics().density);
        form.setPadding(pad, pad / 2, pad, 0);

        final EditText etSignboard = new EditText(requireContext());
        etSignboard.setHint("Signboard (e.g., RECTO)");
        form.addView(etSignboard);

        final EditText etRoute = new EditText(requireContext());
        etRoute.setHint("Route (e.g., Sta. Mesa → Recto)");
        form.addView(etRoute);

        final EditText etCorridor = new EditText(requireContext());
        etCorridor.setHint("Stops / Corridor (e.g., Pureza → Legarda)");
        form.addView(etCorridor);

        new AlertDialog.Builder(requireContext())
                .setTitle("Save a New Route")
                .setView(form)
                .setPositiveButton("Save", (dialog, which) -> {
                    String sb = etSignboard.getText().toString().trim().toUpperCase();
                    String rt = etRoute.getText().toString().trim();
                    String cr = etCorridor.getText().toString().trim();
                    if (rt.isEmpty()) {
                        Toast.makeText(getContext(), "Enter a route name first", Toast.LENGTH_SHORT).show();
                        return;
                    }
                    if (sb.isEmpty()) sb = "JEEPNEY";
                    if (cr.isEmpty()) cr = "Direct local route";

                    routesArray.put(makeRoute(sb, rt, cr, "Est. ₱15.00"));
                    saveRoutes();
                    renderRoutes(LayoutInflater.from(requireContext()));
                })
                .setNegativeButton("Cancel", null)
                .show();
    }

    private void openTab(int navItemId) {
        if (getActivity() instanceof MainActivity) {
            ((MainActivity) getActivity()).selectTab(navItemId);
        }
    }
}