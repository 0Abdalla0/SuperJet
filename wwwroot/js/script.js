/* ==========================================================
   Superjet MVC - Global JavaScript
   Author: ChatGPT
   Description: Enhances UI interactions, validation,
   confirmations, toast notifications, and UX helpers.
========================================================== */

/* ----------------------------------------------------------
   Toast Notification System
---------------------------------------------------------- */

function showToast(message, type = "info") {
    const toast = document.createElement("div");
    toast.className = `superjet-toast superjet-toast-${type}`;
    toast.innerText = message;

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.classList.add("show");
    }, 100);

    setTimeout(() => {
        toast.classList.remove("show");
        setTimeout(() => toast.remove(), 400);
    }, 3000);
}

// Basic CSS injection for toasts
const toastStyle = document.createElement("style");
toastStyle.innerHTML = `
.superjet-toast {
    position: fixed;
    right: 20px;
    top: -60px;
    background: #444;
    color: #fff;
    padding: 12px 18px;
    border-radius: 6px;
    opacity: 0;
    transition: all 0.4s ease;
    z-index: 99999;
}

.superjet-toast.show {
    top: 20px;
    opacity: 1;
}

.superjet-toast-info { background: #006ae0; }
.superjet-toast-success { background: #34c759; }
.superjet-toast-warning { background: #ffcc00; color: #000; }
.superjet-toast-error { background: #d32f2f; }
`;
document.head.appendChild(toastStyle);

/* ----------------------------------------------------------
   Delete Confirmation
---------------------------------------------------------- */

document.addEventListener("DOMContentLoaded", function () {
    const deleteButtons = document.querySelectorAll("form button.btn-danger");

    deleteButtons.forEach(btn => {
        btn.addEventListener("click", function (e) {
            const confirmed = confirm("Are you sure you want to delete this item?");
            if (!confirmed) {
                e.preventDefault();
                return false;
            }
        });
    });
});

/* ----------------------------------------------------------
   Auto-fill price based on selected route
   (If you want this feature later for Tickets)
---------------------------------------------------------- */

function autoFillPrice(routesData, dropdownId, priceInputId) {
    const ddl = document.getElementById(dropdownId);
    const priceBox = document.getElementById(priceInputId);

    if (!ddl || !priceBox) return;

    ddl.addEventListener("change", function () {
        const selectedId = parseInt(this.value);
        const route = routesData.find(r => r.id === selectedId);
        if (route) {
            priceBox.value = route.fare;
            showToast(`Price auto-filled: ${route.fare}`, "info");
        }
    });
}

/* ----------------------------------------------------------
   Validate required fields visually
---------------------------------------------------------- */

document.addEventListener("submit", function (e) {
    const form = e.target;

    if (!form.classList.contains("needs-validation"))
        return;

    let valid = true;

    form.querySelectorAll("input, select").forEach(input => {
        if (input.hasAttribute("required") && !input.value.trim()) {
            valid = false;
            input.classList.add("is-invalid");
        } else {
            input.classList.remove("is-invalid");
        }
    });

    if (!valid) {
        e.preventDefault();
        showToast("Please fill all required fields.", "error");
    }
});

/* ----------------------------------------------------------
   Simple filtering utility
---------------------------------------------------------- */

function filterTable(inputId, tableId) {
    const input = document.getElementById(inputId);
    const table = document.getElementById(tableId);

    if (!input || !table) return;

    input.addEventListener("keyup", function () {
        const filter = this.value.toLowerCase();
        const rows = table.querySelectorAll("tbody tr");

        rows.forEach(row => {
            const text = row.innerText.toLowerCase();
            row.style.display = text.includes(filter) ? "" : "none";
        });
    });
}

/* ----------------------------------------------------------
   Page Initialization Helper
---------------------------------------------------------- */

document.addEventListener("DOMContentLoaded", function () {
    console.log("Superjet JS Loaded ✓");
    showToast("Page Loaded Successfully", "success");
});
