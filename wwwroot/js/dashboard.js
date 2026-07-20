// =====================================================
// TradinPro Journal Dashboard
// dashboard.js
// PART 1 / 2
// =====================================================

Chart.defaults.font.family = "'Segoe UI', sans-serif";
Chart.defaults.color = "#6c757d";
Chart.defaults.plugins.legend.position = "bottom";

function money(value) {
    return "$" + Number(value).toLocaleString(undefined, {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    });
}

// =====================================================
// Monthly Profit Chart
// =====================================================

function createMonthlyChart(labels, data) {

    const canvas = document.getElementById("monthlyChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "bar",

        data: {

            labels: labels,

            datasets: [{

                label: "Monthly Profit",

                data: data,

                borderWidth: 2,

                borderRadius: 8

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false,

            plugins: {

                tooltip: {

                    callbacks: {

                        label: function (ctx) {

                            return money(ctx.raw);

                        }

                    }

                }

            },

            scales: {

                y: {

                    beginAtZero: true

                }

            }

        }

    });

}

// =====================================================
// Equity Curve
// =====================================================

function createEquityChart(labels, data) {

    const canvas = document.getElementById("equityChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "line",

        data: {

            labels: labels,

            datasets: [{

                label: "Equity",

                data: data,

                fill: true,

                tension: .3,

                borderWidth: 3

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false

        }

    });

}

// =====================================================
// Pair Performance
// =====================================================

function createPairChart(labels, data) {

    const canvas = document.getElementById("pairChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "bar",

        data: {

            labels: labels,

            datasets: [{

                label: "Profit",

                data: data,

                borderWidth: 2,

                borderRadius: 6

            }]

        },

        options: {

            indexAxis: "y",

            responsive: true,

            maintainAspectRatio: false

        }

    });

}

// =====================================================
// Daily Profit
// =====================================================

function createDailyChart(labels, data) {

    const canvas = document.getElementById("dailyChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "line",

        data: {

            labels: labels,

            datasets: [{

                label: "Daily P/L",

                data: data,

                tension: .35,

                fill: false,

                borderWidth: 3

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false

        }

    });

}

// =====================================================
// Win Loss Chart
// =====================================================

function createWinLossChart(data) {

    const canvas = document.getElementById("winLossChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "doughnut",

        data: {

            labels: [

                "Wins",

                "Losses"

            ],

            datasets: [{

                data: data,

                borderWidth: 1

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false,

            cutout: "65%"

        }

    });

}

// =====================================================
// Psychology Chart
// =====================================================

function createPsychologyChart() {

    const canvas = document.getElementById("psychologyChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "radar",

        data: {

            labels: [

                "Discipline",

                "Patience",

                "Risk",

                "Confidence",

                "Focus"

            ],

            datasets: [{

                label: "Psychology",

                data: [

                    90,

                    82,

                    75,

                    88,

                    94

                ]

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false

        }

    });

}

// =====================================================
// Fear & Greed
// =====================================================

function createFearGreedChart() {

    const canvas = document.getElementById("fearGreedChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "doughnut",

        data: {

            labels: [

                "Greed",

                "Fear"

            ],

            datasets: [{

                data: [

                    68,

                    32

                ]

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false,

            cutout: "70%"

        }

    });

}

// =====================================================
// Growth Timeline
// =====================================================

function createGrowthTimelineChart() {

    const canvas = document.getElementById("growthTimelineChart");

    if (!canvas) return;

    new Chart(canvas, {

        type: "line",

        data: {

            labels: [

                "Jan",

                "Feb",

                "Mar",

                "Apr",

                "May",

                "Jun",

                "Jul",

                "Aug"

            ],

            datasets: [{

                label: "Balance",

                data: [

                    10000,

                    10400,

                    11050,

                    11700,

                    12100,

                    12800,

                    13600,

                    14550

                ],

                fill: true,

                tension: .3

            }]

        },

        options: {

            responsive: true,

            maintainAspectRatio: false

        }

    });

}

// =====================================================
// Risk Calculator
// =====================================================

function calculateRisk(balance, riskPercent) {

    return (balance * riskPercent) / 100;

}

// =====================================================
// Theme Toggle
// =====================================================

function toggleTheme() {

    document.body.classList.toggle("dark-mode");

    localStorage.setItem(
        "dashboard-theme",
        document.body.classList.contains("dark-mode")
            ? "dark"
            : "light"
    );

}

(function () {

    const theme = localStorage.getItem("dashboard-theme");

    if (theme === "dark") {

        document.body.classList.add("dark-mode");

    }

})();

// =====================================================
// Live Clock
// =====================================================

function startClock() {

    const clock = document.getElementById("liveClock");

    if (!clock) return;

    setInterval(() => {

        const now = new Date();

        clock.innerHTML = now.toLocaleString();

    }, 1000);

}

// =====================================================
// Card Animation
// =====================================================

function animateCards() {

    document.querySelectorAll(".card").forEach((card, index) => {

        card.style.opacity = "0";

        card.style.transform = "translateY(20px)";

        setTimeout(() => {

            card.style.transition = ".5s";

            card.style.opacity = "1";

            card.style.transform = "translateY(0px)";

        }, index * 80);

    });

}

// =====================================================
// Counter Animation
// =====================================================

function animateCounters() {

    document.querySelectorAll("[data-counter]").forEach(el => {

        const end = Number(el.dataset.counter);

        let value = 0;

        const step = end / 40;

        const timer = setInterval(() => {

            value += step;

            if (value >= end) {

                value = end;

                clearInterval(timer);

            }

            el.innerHTML = Math.round(value);

        }, 25);

    });

}

// =====================================================
// Notification
// =====================================================

function showNotification(message, type = "success") {

    const toast = document.createElement("div");

    toast.className =
        "alert alert-" + type;

    toast.style.position = "fixed";

    toast.style.top = "20px";

    toast.style.right = "20px";

    toast.style.zIndex = "9999";

    toast.innerHTML = message;

    document.body.appendChild(toast);

    setTimeout(() => {

        toast.remove();

    }, 3000);

}

// =====================================================
// Export Helpers
// =====================================================

function exportCSV() {

    showNotification("CSV Export Started");

}

function exportExcel() {

    showNotification("Excel Export Started");

}

function exportPDF() {

    showNotification("PDF Export Started");

}

// =====================================================
// Auto Refresh
// =====================================================

function enableAutoRefresh(minutes = 5) {

    setInterval(() => {

        location.reload();

    }, minutes * 60000);

}// =====================================================
// Loading Overlay
// =====================================================

function showLoading() {

    const loader = document.getElementById("loadingOverlay");

    if (loader) {

        loader.style.display = "flex";

    }

}

function hideLoading() {

    const loader = document.getElementById("loadingOverlay");

    if (loader) {

        loader.style.display = "none";

    }

}

// =====================================================
// Keyboard Shortcuts
// =====================================================

document.addEventListener("keydown", function (e) {

    // Ctrl + R = Refresh Dashboard

    if (e.ctrlKey && e.key.toLowerCase() === "r") {

        e.preventDefault();

        location.reload();

    }

    // Ctrl + E = Export CSV

    if (e.ctrlKey && e.key.toLowerCase() === "e") {

        e.preventDefault();

        exportCSV();

    }

    // Ctrl + P = Export PDF

    if (e.ctrlKey && e.key.toLowerCase() === "p") {

        e.preventDefault();

        exportPDF();

    }

});

// =====================================================
// Search Filter
// =====================================================

function filterTable(inputId, tableId) {

    const input = document.getElementById(inputId);

    const table = document.getElementById(tableId);

    if (!input || !table) return;

    const filter = input.value.toLowerCase();

    table.querySelectorAll("tbody tr").forEach(row => {

        row.style.display = row.innerText
            .toLowerCase()
            .includes(filter)
            ? ""
            : "none";

    });

}

// =====================================================
// Responsive Resize
// =====================================================

window.addEventListener("resize", function () {

    console.log("Dashboard resized");

});

// =====================================================
// Welcome Message
// =====================================================

function welcomeMessage() {

    const hour = new Date().getHours();

    let text = "Welcome";

    if (hour < 12)

        text = "☀ Good Morning Trader";

    else if (hour < 18)

        text = "🌤 Good Afternoon Trader";

    else

        text = "🌙 Good Evening Trader";

    console.log(text);

}

// =====================================================
// Dashboard Initialization
// =====================================================

document.addEventListener("DOMContentLoaded", function () {

    animateCards();

    animateCounters();

    startClock();

    welcomeMessage();

    createPsychologyChart();

    createFearGreedChart();

    createGrowthTimelineChart();

    hideLoading();

});

// =====================================================
// Utility Functions
// =====================================================

function scrollTopDashboard() {

    window.scrollTo({

        top: 0,

        behavior: "smooth"

    });

}

function formatMoney(value) {

    return "$" + Number(value).toLocaleString(undefined, {

        minimumFractionDigits: 2,

        maximumFractionDigits: 2

    });

}

function formatPercent(value) {

    return Number(value).toFixed(2) + "%";

}

// =====================================================
// Footer Console
// =====================================================

console.log("====================================");

console.log("TradinPro Journal Dashboard Loaded");

console.log("Version : 1.0");

console.log("Charts : OK");

console.log("Animations : OK");

console.log("Notifications : OK");

console.log("====================================");

// =====================================================
// END OF FILE
// =====================================================