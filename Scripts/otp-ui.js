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

    // Show/Hide password toggle buttons
    document.addEventListener("click", function (e) {
        var btn = e.target.closest("[data-toggle-password]");
        if (!btn) return;
        var targetId = btn.getAttribute("data-toggle-password");
        var input = document.getElementById(targetId);
        if (!input) return;

        if (input.type === "password") {
            input.type = "text";
            btn.textContent = "Hide";
        } else {
            input.type = "password";
            btn.textContent = "Show";
        }
    });

    // Live password strength indicator
    window.bindPasswordStrength = function (inputId, fillId, labelId) {
        var input = document.getElementById(inputId);
        var fill = document.getElementById(fillId);
        var label = document.getElementById(labelId);
        if (!input || !fill || !label) return;

        function evaluate() {
            var val = input.value || "";
            if (!val) {
                fill.style.width = "0%";
                label.textContent = "";
                return;
            }
            var score = 0;
            if (val.length >= 6) score += 1;
            if (val.length >= 10) score += 1;
            if (/[A-Z]/.test(val) && /[a-z]/.test(val)) score += 1;
            if (/\d/.test(val) && /[^A-Za-z0-9]/.test(val)) score += 1;

            if (score <= 1) {
                fill.style.width = "28%";
                fill.style.backgroundColor = "#ef4444";
                label.textContent = "Weak";
                label.style.color = "#dc2626";
            } else if (score === 2) {
                fill.style.width = "60%";
                fill.style.backgroundColor = "#f59e0b";
                label.textContent = "Fair";
                label.style.color = "#d97706";
            } else {
                fill.style.width = "100%";
                fill.style.backgroundColor = "#10b981";
                label.textContent = "Strong";
                label.style.color = "#059669";
            }
        }

        input.addEventListener("input", evaluate);
        evaluate();
    };

    // 6-box segmented OTP widget synced with hidden ASP.NET TextBox
    window.initOtpBoxes = function (containerId, hiddenInputId) {
        var container = document.getElementById(containerId);
        var hiddenInput = document.getElementById(hiddenInputId);
        if (!container || !hiddenInput) return;

        var boxes = container.querySelectorAll(".otp-digit");
        if (!boxes.length) return;

        function syncToHidden() {
            var code = "";
            for (var i = 0; i < boxes.length; i++) {
                code += boxes[i].value || "";
            }
            hiddenInput.value = code;
        }

        function fillFromString(str) {
            var digits = (str || "").replace(/\D/g, "").slice(0, boxes.length);
            for (var i = 0; i < boxes.length; i++) {
                boxes[i].value = digits[i] || "";
            }
            syncToHidden();
            var nextIndex = Math.min(digits.length, boxes.length - 1);
            if (boxes[nextIndex]) boxes[nextIndex].focus();
        }

        // Hydrate if server prefilled hiddenInput
        if (hiddenInput.value) {
            fillFromString(hiddenInput.value);
        }

        for (var i = 0; i < boxes.length; i++) {
            (function (idx) {
                var box = boxes[idx];

                box.addEventListener("input", function () {
                    var digits = box.value.replace(/\D/g, "");
                    if (digits.length > 1) {
                        fillFromString(digits);
                        return;
                    }
                    box.value = digits;
                    syncToHidden();
                    if (digits && idx < boxes.length - 1) {
                        boxes[idx + 1].focus();
                    }
                });

                box.addEventListener("keydown", function (e) {
                    if (e.key === "Backspace" && !box.value && idx > 0) {
                        boxes[idx - 1].value = "";
                        boxes[idx - 1].focus();
                        syncToHidden();
                    } else if (e.key === "ArrowLeft" && idx > 0) {
                        boxes[idx - 1].focus();
                    } else if (e.key === "ArrowRight" && idx < boxes.length - 1) {
                        boxes[idx + 1].focus();
                    }
                });

                box.addEventListener("paste", function (e) {
                    var pasted = (e.clipboardData || window.clipboardData).getData("text");
                    if (pasted) {
                        e.preventDefault();
                        fillFromString(pasted);
                    }
                });

                box.addEventListener("focus", function () {
                    box.select();
                });
            })(i);
        }

        window._fillOtpBoxes = fillFromString;
    };

    window.autoFillDevOtp = function (code) {
        if (typeof window._fillOtpBoxes === "function") {
            window._fillOtpBoxes(code);
        }
    };

    // Countdown helper for Resend OTP button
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
