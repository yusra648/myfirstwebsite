// ===========================
// Password confirmation check
// ===========================
function validatePassword() {
    let pass = document.getElementById("password")?.value;
    let confirm = document.getElementById("confirmPassword")?.value;
    if (pass !== confirm) {
        alert("Passwords do not match!");
        return false;
    }
    return true;
}

// ====================================
// Character counter for message (max 120)
// ====================================
function updateCharCount() {
    let textarea = document.getElementById("messageBox");
    let counter = document.getElementById("charCount");
    if (textarea && counter) {
        let length = textarea.value.length;
        counter.innerText = length + "/120";
        counter.style.color = length > 120 ? "red" : "green";
    }
}

// ====================================
// Mobile number validation (7–15 digits with +)
// ====================================
function validateMobile() {
    let mobile = document.getElementById("mobile-number")?.value;
    let pattern = /^(\+?\d{7,15})$/;
    if (!pattern.test(mobile)) {
        alert("Please enter a valid phone number (7–15 digits, e.g. +923001234567).");
        return false;
    }
    return true;
}

// ====================================
// Username availability check (Dummy)
// ====================================
function checkUsername() {
    let username = document.getElementById("username")?.value;
    if (username?.toLowerCase() === "admin" || username?.toLowerCase() === "test") {
        alert("This username is already taken. Please choose another.");
        return false;
    }
    return true;
}

// ====================================
// Simple Captcha Verification (Static)
// ====================================
function validateCaptcha() {
    let code = document.getElementById("captchaCode")?.innerText;
    let input = document.getElementById("captchaInput")?.value;
    if (code !== input) {
        alert("Captcha does not match!");
        return false;
    }
    return true;
}

// ====================================
// Overall Form Validation (Register)
// ====================================
function validateRegisterForm() {
    if (!validatePassword()) return false;
    if (!validateMobile()) return false;
    if (!checkUsername()) return false;
    if (!validateCaptcha()) return false;
    return true;
}

// ====================================
// Generate Random Captcha
// ====================================
function generateCaptcha() {
    let captcha = Math.floor(1000 + Math.random() * 9000); // 4 digit random
    let captchaField = document.getElementById("captchaCode");
    if (captchaField) {
        captchaField.innerText = captcha;
    }
}

// ====================================
// Logout Function
// ====================================
function logout() {
    window.location.href = "/User/Logout"; // server-side logout
}

// ====================================
// DOM Ready Block
// ====================================
document.addEventListener("DOMContentLoaded", function () {
    generateCaptcha(); // Auto captcha load

    // ====================================
    // Mobile input with intl-tel-input
    // ====================================
    const input = document.querySelector("#mobile-number");
    if (input) {
        const iti = window.intlTelInput(input, {
            initialCountry: "auto",
            separateDialCode: true,
            geoIpLookup: function (callback) {
                fetch("https://ipapi.co/json/")
                    .then(resp => resp.json())
                    .then(resp => callback(resp.country ? resp.country.toLowerCase() : "us"))
                    .catch(() => callback("us"));
            },
            utilsScript: "https://cdn.jsdelivr.net/npm/intl-tel-input@18.1.1/build/js/utils.js",
        });

        // Save full number on form submit
        const form = input.closest("form");
        if (form) {
            form.addEventListener("submit", function () {
                input.value = iti.getNumber(); // Full number + country code
            });
        }
    }
});

// ====================================
// Send OTP (Dummy)
// ====================================
function sendOTP() {
    alert("OTP sent to your mobile number!");
    // TODO: Implement actual OTP sending logic
}

// ====================================
// Handle Register Button (Optional Placeholder)
// ====================================
function handleRegister(event) {
    event.preventDefault();
    alert("Registration form submitted!");
    // TODO: Implement full register logic
}
