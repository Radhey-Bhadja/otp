(function () {
    "use strict";

    // Restrict elements with data-digits-only="true" to numeric digits
    document.addEventListener("input", function (e) {
        var el = e.target;
        if (el && el.getAttribute("data-digits-only") === "true") {
            var cleaned = el.value.replace(/\D/g, "");
            if (el.value !== cleaned) {
                el.value = cleaned;
            }
        }
    });

    // Expose countdown helper for Resend OTP button
    window.startOtpResendCountdown = function (buttonId, seconds) {
        var btn = document.getElementById(buttonId);
        if (!btn) return;

        var remaining = parseInt(seconds, 10);
        if (isNaN(remaining) || remaining <= 0) {
            btn.disabled = false;
            return;
        }

        var defaultLabel = btn.getAttribute("data-default-label") || "Resend OTP";
        btn.setAttribute("data-default-label", defaultLabel);
        btn.disabled = true;

        function render() {
            if (remaining <= 0) {
                btn.disabled = false;
                if (btn.tagName === "INPUT") {
                    btn.value = defaultLabel;
                } else {
                    btn.textContent = defaultLabel;
                }
                return;
            }
            var label = defaultLabel + " (" + remaining + "s)";
            if (btn.tagName === "INPUT") {
                btn.value = label;
            } else {
                btn.textContent = label;
            }
            remaining -= 1;
            window.setTimeout(render, 1000);
        }

        render();
    };
})();
