(function () {
    "use strict";

    var selectedCase = null, selectedSev = null;

    // Clock
    function tick() {
        var el = document.getElementById("clock");
        if (el) el.textContent = new Date().toLocaleTimeString("en-GB");
    }
    tick(); setInterval(tick, 1000);

    // GPS (FR-2.1)
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(
            function (pos) {
                var lat = pos.coords.latitude.toFixed(4);
                var lng = pos.coords.longitude.toFixed(4);
                document.getElementById("coordsDisplay").textContent = lat + "\u00B0 N, " + lng + "\u00B0 E";
                document.getElementById("hdnLat").value = lat;
                document.getElementById("hdnLng").value = lng;
                var b = document.getElementById("gpsBadge");
                if (b) { b.textContent = "AML LOCKED"; b.style.color = "#4ade80"; }
            },
            function () {
                document.getElementById("coordsDisplay").textContent = "GPS unavailable";
                var b = document.getElementById("gpsBadge");
                if (b) { b.textContent = "NO SIGNAL"; b.style.color = "#f87171"; }
            },
            { timeout: 8000, maximumAge: 0, enableHighAccuracy: true }
        );
    }

    window.selectCase = function (btn) {
        document.querySelectorAll(".case-btn").forEach(function (b) {
            b.classList.remove("selected"); b.setAttribute("aria-pressed", "false");
        });
        btn.classList.add("selected"); btn.setAttribute("aria-pressed", "true");
        selectedCase = btn.dataset.case;
        document.getElementById("hdnCase").value = selectedCase;
        checkReady();
    };

    window.selectSev = function (btn) {
        document.querySelectorAll(".sev-btn").forEach(function (b) {
            b.classList.remove("selected"); b.setAttribute("aria-pressed", "false");
        });
        btn.classList.add("selected"); btn.setAttribute("aria-pressed", "true");
        selectedSev = btn.dataset.sev;
        document.getElementById("hdnSev").value = selectedSev;
        checkReady();
    };

    function checkReady() {
        var sb = document.getElementById("submitBtn");
        if (sb) sb.disabled = !(selectedCase && selectedSev);
    }

    window.submitDispatch = function () {
        if (!selectedCase || !selectedSev) return;
        var sb = document.getElementById("submitBtn");
        var bt = document.getElementById("btnText");
        if (sb) sb.disabled = true;
        if (bt) bt.textContent = "?  Dispatching\u2026";
        document.getElementById("dispatchForm").submit();
    };

    window.addEventListener("pageshow", function (e) {
        if (e.persisted) {
            var sb = document.getElementById("submitBtn");
            var bt = document.getElementById("btnText");
            if (sb) sb.disabled = !(selectedCase && selectedSev);
            if (bt) bt.innerHTML = "?? &nbsp;Dispatch Emergency";
        }
    });
})();
