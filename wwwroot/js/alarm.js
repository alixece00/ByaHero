document.addEventListener("DOMContentLoaded", () => {
    // ---- demo settings (fake trip until real GPS/backend is connected) ----
    const TOTAL_METERS = 1200;   
    const STEP_METERS = 40;      
    const METERS_PER_MIN = 200;  
    const SNOOZE_MS = 10000;

    let tripTimer = null;
    let snoozeTimer = null;

    function stopAlarm() {
        clearInterval(tripTimer);
        clearTimeout(snoozeTimer);
        tripTimer = null;
        snoozeTimer = null;
        const banner = document.getElementById("ringBanner");
        if (banner) banner.classList.add("d-none");
    }

    // Show the empty state when the last saved route is deleted
    function refreshSavedRoutes() {
        const section = document.getElementById("routesSection");
        if (!section) return; // not on the Saved Routes page

        const count = document.querySelectorAll(".route-col").length;
        document.getElementById("savedCount").textContent = count;

        const isEmpty = count === 0;
        section.classList.toggle("d-none", isEmpty);
        document.getElementById("emptyState").classList.toggle("d-none", !isEmpty);
        document.getElementById("subEmpty").classList.toggle("d-none", !isEmpty);
        document.getElementById("subFilled").classList.toggle("d-none", isEmpty);
    }

    // ---- Delete buttons (works for cards added later too) ----
    document.addEventListener("click", e => {
        const btn = e.target.closest(".btn-delete");
        if (!btn) return;
        const card = btn.closest(".alert-item, .route-col");
        if (!card || !confirm("Delete this item?")) return;
        if (card.id === "activeAlert") stopAlarm();
        card.remove();
        refreshSavedRoutes();
    });

    // Everything below only exists on the Drop-Off Alarm page
    const turnOnBtn = document.getElementById("turnOnBtn");
    if (!turnOnBtn) return;

    const input = document.getElementById("destinationInput");
    const error = document.getElementById("destinationError");
    const holder = document.getElementById("activeAlertHolder");
    const template = document.getElementById("activeAlertTemplate");
    const banner = document.getElementById("ringBanner");
    const ringDetail = document.getElementById("ringDetail");
    const chips = document.querySelectorAll(".chip");

    // Prefill the stop when coming from Saved Routes (?destination=...)
    const preset = new URLSearchParams(window.location.search).get("destination");
    if (preset) input.value = preset;

    // Radius chips: only one active at a time
    chips.forEach(chip => {
        chip.addEventListener("click", () => {
            chips.forEach(c => c.classList.remove("active"));
            chip.classList.add("active");
        });
    });

    const radiusLabel = m => (m >= 1000 ? (m / 1000) + " km" : m + " m");
    const distLabel = m => (m >= 1000 ? (m / 1000).toFixed(1) + " km" : Math.round(m) + " m");

    function beep() {
        try {
            const ctx = new AudioContext();
            const osc = ctx.createOscillator();
            osc.connect(ctx.destination);
            osc.start();
            setTimeout(() => { osc.stop(); ctx.close(); }, 500);
        } catch { /* sound not supported */ }
    }

    function showBanner(destination, remaining) {
        ringDetail.textContent = `${destination} · ${Math.round(remaining)} m away — Get ready to alight`;
        banner.classList.remove("d-none");
        banner.scrollIntoView({ behavior: "smooth", block: "nearest" });
        if (document.getElementById("soundToggle").checked) beep();
        if (document.getElementById("vibrationToggle").checked && navigator.vibrate) {
            navigator.vibrate([300, 150, 300]);
        }
    }

    // ---- Turn on Alarm: create the active card and start the trip ----
    turnOnBtn.addEventListener("click", () => {
        const destination = input.value.trim();
        if (!destination) {
            error.classList.remove("d-none");
            input.focus();
            return;
        }
        error.classList.add("d-none");

        // only one active alarm at a time
        stopAlarm();
        const old = document.getElementById("activeAlert");
        if (old) old.remove();

        const radius = Number(document.querySelector(".chip.active").dataset.meters);
        const card = template.content.cloneNode(true);
        card.querySelector(".js-title").textContent = "Heading to " + destination;
        card.querySelector(".js-radius").textContent = radiusLabel(radius);
        holder.appendChild(card);

        const cardEl = document.getElementById("activeAlert");
        const distEl = cardEl.querySelector(".js-distance");
        const etaEl = cardEl.querySelector(".js-eta");
        const barEl = cardEl.querySelector(".js-bar");
        const pctEl = cardEl.querySelector(".js-percent");

        let remaining = TOTAL_METERS;

        function update() {
            distEl.textContent = distLabel(remaining);
            etaEl.textContent = Math.max(1, Math.ceil(remaining / METERS_PER_MIN)) + " min";
            const pct = Math.round(((TOTAL_METERS - remaining) / TOTAL_METERS) * 100);
            barEl.style.width = pct + "%";
            pctEl.textContent = pct + "% of trip";
        }
        update();

        // Cancel via the switch or the button
        cardEl.querySelector(".js-cancel").addEventListener("click", () => {
            stopAlarm();
            cardEl.remove();
        });
        cardEl.querySelector(".js-switch").addEventListener("change", e => {
            if (!e.target.checked) { stopAlarm(); cardEl.remove(); }
        });

        // The condition: ring when the remaining distance is within the radius
        tripTimer = setInterval(() => {
            remaining = Math.max(0, remaining - STEP_METERS);
            update();
            if (remaining <= radius) {
                clearInterval(tripTimer);
                tripTimer = null;
                showBanner(destination, remaining);
            }
        }, 1000);

        // Snooze: hide the banner, ring again after a short delay
        document.getElementById("snoozeBtn").onclick = () => {
            banner.classList.add("d-none");
            snoozeTimer = setTimeout(() => showBanner(destination, remaining), SNOOZE_MS);
        };

        // Dismiss: stop everything and remove the alert
        document.getElementById("dismissBtn").onclick = () => {
            stopAlarm();
            cardEl.remove();
        };
    });
});