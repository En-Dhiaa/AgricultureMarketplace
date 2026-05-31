function toggleTheme() {
    const html = document.documentElement;

    // 🔥 Flash effect element
    const flash = document.createElement("div");
    flash.className = "theme-flash";
    document.body.appendChild(flash);

    // toggle theme
    const isDark = html.classList.toggle("dark");

    localStorage.setItem("theme", isDark ? "dark" : "light");

    updateThemeIcon();

    // remove flash after animation
    setTimeout(() => {
        flash.remove();
    }, 500);
}
function updateThemeIcon() {
    const btn = document.getElementById("theme-toggle");
    const icon = btn.querySelector("img");

    const isDark = document.documentElement.classList.contains("dark");

    icon.src = isDark
        ? "https://cdn-icons-png.flaticon.com/512/869/869869.png"   // sun
        : "https://cdn-icons-png.flaticon.com/512/1164/1164954.png"; // moon
}

function initTheme() {
    // 🔥 FORCE LIGHT MODE ON FIRST LOAD
    document.documentElement.classList.remove("dark");

    // تأكيد حفظ الحالة كـ light
    localStorage.setItem("theme", "light");

    updateThemeIcon();
}


/* مهم جداً: تشغيل تلقائي عند تحميل الصفحة */
document.addEventListener("DOMContentLoaded", initTheme);