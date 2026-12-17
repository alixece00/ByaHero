package com.example.byahero;

import android.content.Context;
import android.graphics.Color;
import android.graphics.Paint;
import android.graphics.drawable.GradientDrawable;
import android.os.Bundle;
import android.view.LayoutInflater;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.view.inputmethod.EditorInfo;
import android.widget.EditText;
import android.widget.TextView;
import android.widget.Toast;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;
import androidx.core.content.ContextCompat;
import androidx.fragment.app.Fragment;

import org.osmdroid.config.Configuration;
import org.osmdroid.tileprovider.tilesource.TileSourceFactory;
import org.osmdroid.util.BoundingBox;
import org.osmdroid.util.GeoPoint;
import org.osmdroid.views.CustomZoomButtonsController;
import org.osmdroid.views.MapView;
import org.osmdroid.views.overlay.Marker;
import org.osmdroid.views.overlay.Polyline;

import java.io.File;
import java.util.ArrayList;
import java.util.List;

public class SignboardFragment extends Fragment {

    private EditText etSignboard;
    private TextView chipQuiapo, chipCubao, chipRecto, chipUn;
    private TextView tvMapCorridor, tvRouteDirection, tvFareEstimate;
    private TextView tvStop1, tvStop2, tvStop3;
    private MapView mapView;

    private String stop1Name = "Cubao";
    private String stop2Name = "Recto";
    private String stop3Name = "Quiapo Church";

    @Nullable
    @Override
    public View onCreateView(@NonNull LayoutInflater inflater,
                             @Nullable ViewGroup container,
                             @Nullable Bundle savedInstanceState) {

        // osmdroid must be configured BEFORE the MapView is inflated
        Context appCtx = requireContext().getApplicationContext();
        Configuration.getInstance().setUserAgentValue("ByaHero/1.0 (Android; contact: austrialordares@gmail.com)");
        File osmBase = new File(appCtx.getFilesDir(), "osmdroid");
        Configuration.getInstance().setOsmdroidBasePath(osmBase);
        Configuration.getInstance().setOsmdroidTileCache(new File(osmBase, "tiles"));

        View view = inflater.inflate(R.layout.fragment_signboard, container, false);

        etSignboard = view.findViewById(R.id.et_signboard_input);
        chipQuiapo = view.findViewById(R.id.chip_quiapo);
        chipCubao = view.findViewById(R.id.chip_cubao);
        chipRecto = view.findViewById(R.id.chip_recto);
        chipUn = view.findViewById(R.id.chip_un);

        tvMapCorridor = view.findViewById(R.id.tv_map_corridor);
        tvRouteDirection = view.findViewById(R.id.tv_route_direction);
        tvFareEstimate = view.findViewById(R.id.tv_fare_estimate);
        tvStop1 = view.findViewById(R.id.tv_stop_1);
        tvStop2 = view.findViewById(R.id.tv_stop_2);
        tvStop3 = view.findViewById(R.id.tv_stop_3);

        setupMap(view);

        view.findViewById(R.id.btn_signboard_back).setOnClickListener(v -> openTab(R.id.nav_home));

        chipQuiapo.setOnClickListener(v -> decodeSignboard("QUIAPO"));
        chipCubao.setOnClickListener(v -> decodeSignboard("CUBAO"));
        chipRecto.setOnClickListener(v -> decodeSignboard("RECTO"));
        chipUn.setOnClickListener(v -> decodeSignboard("UNITED NATIONS"));

        view.findViewById(R.id.btn_signboard_search).setOnClickListener(v ->
                decodeSignboard(etSignboard.getText().toString().trim()));

        etSignboard.setOnEditorActionListener((v, actionId, event) -> {
            if (actionId == EditorInfo.IME_ACTION_SEARCH) {
                decodeSignboard(etSignboard.getText().toString().trim());
                return true;
            }
            return false;
        });

        view.findViewById(R.id.btn_alarm_stop_1).setOnClickListener(v -> triggerAlarmForStop(stop1Name));
        view.findViewById(R.id.btn_alarm_stop_2).setOnClickListener(v -> triggerAlarmForStop(stop2Name));
        view.findViewById(R.id.btn_alarm_stop_3).setOnClickListener(v -> triggerAlarmForStop(stop3Name));

        view.findViewById(R.id.btn_check_stop).setOnClickListener(v -> {
            String currentSignboard = etSignboard.getText().toString().trim().toUpperCase();
            if (currentSignboard.isEmpty()) {
                currentSignboard = "QUIAPO";
            }

            StopCheckerFragment checkerFragment = StopCheckerFragment.newInstance(
                    currentSignboard,
                    tvRouteDirection.getText().toString(),
                    stop1Name,
                    stop3Name
            );

            getParentFragmentManager()
                    .beginTransaction()
                    .replace(R.id.fragment_container, checkerFragment)
                    .addToBackStack(null)
                    .commit();
        });

        view.findViewById(R.id.btn_save_signboard_route).setOnClickListener(v ->
                Toast.makeText(getContext(),
                        "Saved route: " + tvRouteDirection.getText(),
                        Toast.LENGTH_SHORT).show());

        decodeSignboard("QUIAPO");
        return view;
    }

    // ───────────────────────── MAP ─────────────────────────

    private void setupMap(View view) {
        mapView = view.findViewById(R.id.map_route);
        mapView.setTileSource(TileSourceFactory.MAPNIK);
        mapView.setMultiTouchControls(true);            // pinch to zoom, drag to pan
        mapView.setMinZoomLevel(10.0);
        mapView.setMaxZoomLevel(19.0);
        mapView.setHorizontalMapRepetitionEnabled(false);
        mapView.setVerticalMapRepetitionEnabled(false);
        mapView.getZoomController().setVisibility(
                CustomZoomButtonsController.Visibility.SHOW_AND_FADEOUT);
        mapView.getController().setZoom(13.0);
        mapView.getController().setCenter(new GeoPoint(14.6042, 121.0000));

        // The map lives inside a ScrollView: stop the ScrollView from stealing drags
        mapView.setOnTouchListener((v, event) -> {
            switch (event.getActionMasked()) {
                case MotionEvent.ACTION_DOWN:
                case MotionEvent.ACTION_POINTER_DOWN:
                case MotionEvent.ACTION_MOVE:
                    v.getParent().requestDisallowInterceptTouchEvent(true);
                    break;
                case MotionEvent.ACTION_UP:
                case MotionEvent.ACTION_CANCEL:
                    v.getParent().requestDisallowInterceptTouchEvent(false);
                    break;
            }
            return false; // let the MapView handle the gesture itself
        });
    }

    private void drawRoute(List<GeoPoint> path, String startName, String endName) {
        if (mapView == null || path.size() < 2) return;

        mapView.getOverlays().clear();

        Polyline line = new Polyline();
        line.setPoints(path);
        line.getOutlinePaint().setColor(ContextCompat.getColor(requireContext(), R.color.byahero_blue));
        line.getOutlinePaint().setStrokeWidth(10f);
        line.getOutlinePaint().setStrokeCap(Paint.Cap.ROUND);
        line.getOutlinePaint().setStrokeJoin(Paint.Join.ROUND);
        mapView.getOverlays().add(line);

        // Boarding area (green) and route end (blue): matches the map key
        mapView.getOverlays().add(makeMarker(path.get(0), startName, Color.parseColor("#0F8A5F")));
        mapView.getOverlays().add(makeMarker(path.get(path.size() - 1), endName,
                ContextCompat.getColor(requireContext(), R.color.byahero_blue)));

        final BoundingBox box = BoundingBox.fromGeoPoints(path);
        final int pad = (int) (28 * getResources().getDisplayMetrics().density);
        if (mapView.getWidth() > 0 && mapView.getHeight() > 0) {
            mapView.zoomToBoundingBox(box, true, pad);
        } else {
            // first draw happens before layout, so wait for it
            mapView.addOnFirstLayoutListener((v, l, t, r, b) ->
                    mapView.zoomToBoundingBox(box, false, pad));
        }
        mapView.invalidate();
    }

    private Marker makeMarker(GeoPoint point, String title, int color) {
        float density = getResources().getDisplayMetrics().density;
        int size = (int) (14 * density);

        GradientDrawable dot = new GradientDrawable();
        dot.setShape(GradientDrawable.OVAL);
        dot.setColor(color);
        dot.setStroke((int) (2 * density), Color.WHITE);
        dot.setSize(size, size);

        Marker marker = new Marker(mapView);
        marker.setPosition(point);
        marker.setIcon(dot);
        marker.setTitle(title);
        marker.setAnchor(Marker.ANCHOR_CENTER, Marker.ANCHOR_CENTER);
        return marker;
    }

    /** Builds a list from lat,lng,lat,lng,... pairs. */
    private List<GeoPoint> pts(double... latLng) {
        List<GeoPoint> list = new ArrayList<>();
        for (int i = 0; i + 1 < latLng.length; i += 2) {
            list.add(new GeoPoint(latLng[i], latLng[i + 1]));
        }
        return list;
    }

    @Override
    public void onResume() {
        super.onResume();
        if (mapView != null) mapView.onResume();
    }

    @Override
    public void onPause() {
        super.onPause();
        if (mapView != null) mapView.onPause();
    }

    @Override
    public void onDestroyView() {
        if (mapView != null) {
            mapView.onDetach();
            mapView = null;
        }
        super.onDestroyView();
    }

    // ───────────────────────── DECODER ─────────────────────────

    private void decodeSignboard(String rawInput) {
        String key = rawInput.toUpperCase();
        if (key.isEmpty()) {
            Toast.makeText(getContext(), "Enter a signboard text first", Toast.LENGTH_SHORT).show();
            return;
        }
        etSignboard.setText(key);
        highlightChip(key);

        List<GeoPoint> path;

        if (key.contains("CUBAO")) {
            tvRouteDirection.setText("Divisoria → Cubao");
            tvFareEstimate.setText("Est. ₱15–₱25");
            tvMapCorridor.setText("Recto → Sta. Mesa → Aurora Blvd");
            stop1Name = "Recto / Legarda";
            stop2Name = "Pureza / Stop & Shop";
            stop3Name = "Araneta City Cubao";
            path = pts(
                    14.6010, 120.9713,   // Divisoria
                    14.6030, 120.9850,   // Recto
                    14.6012, 120.9925,   // Legarda
                    14.6045, 121.0052,   // Pureza
                    14.6040, 121.0171,   // V. Mapa
                    14.6107, 121.0262,   // J. Ruiz
                    14.6130, 121.0343,   // Gilmore
                    14.6184, 121.0425,   // Betty Go-Belmonte
                    14.6226, 121.0529);  // Araneta City, Cubao
            drawRoute(path, "Divisoria", "Araneta City Cubao");
        } else if (key.contains("RECTO")) {
            tvRouteDirection.setText("Sta. Mesa → Recto");
            tvFareEstimate.setText("Est. ₱13–₱15");
            tvMapCorridor.setText("Magsaysay Blvd → Legarda → Recto");
            stop1Name = "Pureza LRT Station";
            stop2Name = "Legarda / Bustillos";
            stop3Name = "Recto Ave / Isetann";
            path = pts(
                    14.6010, 121.0110,   // Sta. Mesa
                    14.6045, 121.0052,   // Pureza
                    14.6012, 120.9925,   // Legarda
                    14.6030, 120.9850);  // Recto / Isetann
            drawRoute(path, "Sta. Mesa", "Recto Ave / Isetann");
        } else if (key.contains("UNITED") || key.equals("UN")) {
            tvRouteDirection.setText("Fairview → United Nations");
            tvFareEstimate.setText("Est. ₱15–₱30");
            tvMapCorridor.setText("España → Quiapo → Taft Ave");
            stop1Name = "España / UST";
            stop2Name = "Quiapo / Lawton";
            stop3Name = "UN Avenue LRT";
            path = pts(
                    14.7340, 121.0580,   // Fairview
                    14.6540, 121.0490,   // Philcoa
                    14.6420, 121.0370,   // Quezon Ave
                    14.6190, 121.0040,   // Welcome Rotonda
                    14.6097, 120.9890,   // España / UST
                    14.5934, 120.9805,   // Lawton
                    14.5824, 120.9847);  // UN Avenue
            drawRoute(path, "Fairview", "UN Avenue LRT");
        } else {
            // Default QUIAPO
            tvRouteDirection.setText("Cubao → Quiapo");
            tvFareEstimate.setText("Est. ₱13–₱20");
            tvMapCorridor.setText("Aurora Blvd → Legarda → Quiapo");
            stop1Name = "Cubao";
            stop2Name = "Recto";
            stop3Name = "Quiapo Church";
            path = pts(
                    14.6226, 121.0529,   // Cubao
                    14.6184, 121.0425,   // Betty Go-Belmonte
                    14.6130, 121.0343,   // Gilmore
                    14.6107, 121.0262,   // J. Ruiz
                    14.6040, 121.0171,   // V. Mapa
                    14.6045, 121.0052,   // Pureza
                    14.6012, 120.9925,   // Legarda
                    14.6030, 120.9850,   // Recto
                    14.5992, 120.9838);  // Quiapo Church
            drawRoute(path, "Cubao", "Quiapo Church");
        }

        tvStop1.setText(stop1Name);
        tvStop2.setText(stop2Name);
        tvStop3.setText(stop3Name);
    }

    private void highlightChip(String active) {
        resetChip(chipQuiapo);
        resetChip(chipCubao);
        resetChip(chipRecto);
        resetChip(chipUn);

        if (active.contains("QUIAPO")) selectChip(chipQuiapo);
        else if (active.contains("CUBAO")) selectChip(chipCubao);
        else if (active.contains("RECTO")) selectChip(chipRecto);
        else if (active.contains("UNITED") || active.equals("UN")) selectChip(chipUn);
    }

    private void resetChip(TextView chip) {
        chip.setBackgroundResource(R.drawable.bg_chip_inactive);
        chip.setTextColor(getResources().getColor(R.color.byahero_blue, null));
    }

    private void selectChip(TextView chip) {
        chip.setBackgroundResource(R.drawable.bg_yellow_pill);
        chip.setTextColor(getResources().getColor(R.color.text_dark, null));
    }

    private void triggerAlarmForStop(String stopName) {
        Toast.makeText(getContext(), "Setting alarm for: " + stopName, Toast.LENGTH_SHORT).show();
        openTab(R.id.nav_alarm);
    }

    private void openTab(int navItemId) {
        if (getActivity() instanceof MainActivity) {
            ((MainActivity) getActivity()).selectTab(navItemId);
        }
    }
}