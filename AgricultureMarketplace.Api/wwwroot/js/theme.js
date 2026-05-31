// theme.js
function toggleTheme() {
    const html = document.documentElement;
    html.classList.toggle("dark");

    const isDark = html.classList.contains("dark");
    localStorage.setItem("theme", isDark ? "dark" : "light");

    // Update theme button icon
    const themeBtn = document.getElementById('theme-toggle');
    if (themeBtn) {
        const icon = themeBtn.querySelector('i');
        if (icon) {
            icon.className = isDark ? "fas fa-sun" : "fas fa-moon";
        }
    }
}

function initTheme() {
    const saved = localStorage.getItem("theme");
    const html = document.documentElement;

    if (saved === "dark") {
        html.classList.add("dark");
        // Update icon if theme button exists
        const themeBtn = document.getElementById('theme-toggle');
        if (themeBtn) {
            const icon = themeBtn.querySelector('i');
            if (icon) icon.className = "fas fa-sun";
        }
    } else {
        html.classList.remove("dark");
        const themeBtn = document.getElementById('theme-toggle');
        if (themeBtn) {
            const icon = themeBtn.querySelector('i');
            if (icon) icon.className = "fas fa-moon";
        }
    }
}

// Initialize theme immediately
initTheme();