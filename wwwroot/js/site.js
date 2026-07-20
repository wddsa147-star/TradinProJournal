// ==========================================
// TradinProJournal Professional UI
// site.js
// ==========================================

document.addEventListener("DOMContentLoaded", function () {

    initializeTheme();

    initializeSidebar();

    initializeAnimations();

    initializeScrollTop();

});

// ==========================================
// Dark / Light Mode
// ==========================================

function initializeTheme() {

    const button = document.getElementById("themeToggle");

    if (!button)
        return;

    const savedTheme = localStorage.getItem("theme");

    if (savedTheme === "dark") {

        document.body.classList.add("dark-mode");

        button.innerHTML = "☀️";

    }

    button.addEventListener("click", function () {

        document.body.classList.toggle("dark-mode");

        if (document.body.classList.contains("dark-mode")) {

            localStorage.setItem("theme", "dark");

            button.innerHTML = "☀️";

        }
        else {

            localStorage.setItem("theme", "light");

            button.innerHTML = "🌙";

        }

    });

}

// ==========================================
// Mobile Sidebar
// ==========================================

function initializeSidebar() {

    const sidebar = document.querySelector(".sidebar");

    const toggle = document.getElementById("sidebarToggle");

    if (!sidebar || !toggle)
        return;

    toggle.addEventListener("click", function () {

        sidebar.classList.toggle("show");

    });

}

// ==========================================
// Card Animation
// ==========================================

function initializeAnimations() {

    const cards = document.querySelectorAll(".card");

    cards.forEach(function (card) {

        card.addEventListener("mouseenter", function () {

            card.style.transform = "translateY(-5px)";

        });

        card.addEventListener("mouseleave", function () {

            card.style.transform = "translateY(0px)";

        });

    });

}

// ==========================================
// Toast Notification
// ==========================================

function showToast(message, type = "success") {

    const toast = document.createElement("div");

    toast.className = "toast-message";

    if (type === "success") {

        toast.style.background = "#198754";

    }
    else {

        toast.style.background = "#dc3545";

    }

    toast.innerHTML = message;

    toast.style.position = "fixed";

    toast.style.top = "20px";

    toast.style.right = "20px";

    toast.style.padding = "12px 20px";

    toast.style.color = "white";

    toast.style.borderRadius = "8px";

    toast.style.zIndex = "9999";

    toast.style.boxShadow = "0 10px 25px rgba(0,0,0,.2)";

    document.body.appendChild(toast);

    setTimeout(function () {

        toast.remove();

    }, 3000);

}

// ==========================================
// Scroll To Top
// ==========================================

function initializeScrollTop() {

    const button = document.createElement("button");

    button.innerHTML = "↑";

    button.id = "scrollTopBtn";

    button.style.position = "fixed";

    button.style.bottom = "20px";

    button.style.right = "20px";

    button.style.display = "none";

    button.style.padding = "10px 15px";

    button.style.border = "none";

    button.style.borderRadius = "50%";

    button.style.background = "#2563eb";

    button.style.color = "#fff";

    button.style.cursor = "pointer";

    button.style.zIndex = "999";

    document.body.appendChild(button);

    window.addEventListener("scroll", function () {

        if (window.scrollY > 250) {

            button.style.display = "block";

        }
        else {

            button.style.display = "none";

        }

    });

    button.addEventListener("click", function () {

        window.scrollTo({

            top: 0,

            behavior: "smooth"

        });

    });

}

// ==========================================
// Keyboard Shortcuts
// ==========================================

document.addEventListener("keydown", function (e) {

    if (e.altKey && e.key === "a") {

        window.location.href = "/AddTrade";

    }

    if (e.altKey && e.key === "d") {

        window.location.href = "/Dashboard";

    }

    if (e.altKey && e.key === "h") {

        window.location.href = "/TradeHistory";

    }

});

// ==========================================
// Active Sidebar Menu
// ==========================================

const currentPath = window.location.pathname;

document.querySelectorAll(".sidebar-menu a").forEach(function (link) {

    if (link.getAttribute("href") === currentPath) {

        link.classList.add("active");

    }

});

// ==========================================
// Console Message
// ==========================================

console.log("TradinProJournal Professional UI Loaded Successfully");