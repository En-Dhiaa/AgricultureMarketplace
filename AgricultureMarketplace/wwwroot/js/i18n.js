// i18n.js
const translations = {
    en: {
        // Login page
        login_title: "Welcome to My Smart Farm",
        login_subtitle: "Login to manage your crops",
        login_btn: "Login",
        no_account: "Don't have an account?",
        register_link: "Create New Account",

        // Register page
        register_title: "New Farmer Account",
        register_subtitle: "Join the smart farmers family",
        register_btn: "Create Account",
        have_account: "Already have an account?",
        login_link: "Login",

        // Common labels
        email_ar: "Email Address",
        password_ar: "Password",
        fullname_ar: "Full Name",
        confirm_ar: "Confirm Password",

        // Messages
        login_error: "Login failed. Please check your credentials.",
        login_success: "Login successful! Redirecting...",
        register_error: "Registration failed. Email may already exist.",
        register_success: "Account created successfully! Redirecting to login...",
        password_mismatch: "Passwords do not match!",
        fill_fields: "Please fill in all fields"
    },
    ar: {
        // Login page
        login_title: "مرحباً في مزرعتي الذكية",
        login_subtitle: "سجل الدخول لإدارة محاصيلك",
        login_btn: "دخول",
        no_account: "ليس لديك حساب؟",
        register_link: "إنشاء حساب جديد",

        // Register page
        register_title: "حساب مزارع جديد",
        register_subtitle: "انضم إلى عائلة المزارعين الذكيين",
        register_btn: "إنشاء حساب",
        have_account: "لديك حساب بالفعل؟",
        login_link: "تسجيل الدخول",

        // Common labels
        email_ar: "البريد الإلكتروني",
        password_ar: "كلمة المرور",
        fullname_ar: "الاسم الكامل",
        confirm_ar: "تأكيد كلمة المرور",

        // Messages
        login_error: "فشل تسجيل الدخول. تحقق من بياناتك.",
        login_success: "تم الدخول بنجاح! جارٍ التوجيه...",
        register_error: "فشل إنشاء الحساب. البريد مستخدم ربما.",
        register_success: "تم إنشاء الحساب بنجاح! جارٍ التوجيه لتسجيل الدخول...",
        password_mismatch: "كلمتا المرور غير متطابقتين!",
        fill_fields: "يرجى ملء جميع الحقول"
    }
};

let currentLang = 'ar';

function switchLang(lang) {
    currentLang = lang;
    const html = document.documentElement;

    html.setAttribute('dir', lang === 'ar' ? 'rtl' : 'ltr');
    html.setAttribute('lang', lang);

    // 🔥 إصلاح فعلي للـ layout
    document.body.classList.remove("rtl", "ltr");
    document.body.classList.add(lang === "ar" ? "rtl" : "ltr");

    document.querySelectorAll("[data-i18n]").forEach(el => {
        const key = el.dataset.i18n;
        if (translations[lang][key]) {
            el.innerText = translations[lang][key];
        }
    });

    updatePlaceholders(lang);

    localStorage.setItem('preferred_language', lang);
    // إعادة تحديث placeholders بعد تغيير اللغة
    setTimeout(() => {
        updatePlaceholders(lang);
    }, 50); 
    // Update all elements with data-i18n attribute
    document.querySelectorAll("[data-i18n]").forEach(el => {
        const key = el.dataset.i18n;
        if (translations[lang][key]) {
            el.innerText = translations[lang][key];
        }
    });

    // Update active state on language buttons
    const arBtn = document.getElementById('lang-ar');
    const enBtn = document.getElementById('lang-en');
    if (arBtn && enBtn) {
        if (lang === 'ar') {
            arBtn.classList.add('active');
            enBtn.classList.remove('active');
        } else {
            enBtn.classList.add('active');
            arBtn.classList.remove('active');
        }
    }

    // Update placeholders if needed
    updatePlaceholders(lang);

    // Save preference
    localStorage.setItem('preferred_language', lang);
}

function updatePlaceholders(lang) {
    const emailInputs = document.querySelectorAll('input[type="email"]');
    const passInputs = document.querySelectorAll('input[type="password"]');
    const nameInputs = document.querySelectorAll('#fullName');

    if (lang === 'ar') {
        emailInputs.forEach(el => el.placeholder = "مثال@مزرعة.كوم");
        passInputs.forEach(el => {
            if (!el.id === 'confirmPassword') el.placeholder = "••••••••";
           
        });
        nameInputs.forEach(el => el.placeholder = ".... ضياء عبد الرحمن ");
    } else {
        emailInputs.forEach(el => el.placeholder = "example@farm.com");
        passInputs.forEach(el => el.placeholder = "••••••••");
        nameInputs.forEach(el => el.placeholder = "Dhiaa Bakr");
    }
}

function initLanguage() {
    const saved = localStorage.getItem('preferred_language');
    if (saved && (saved === 'ar' || saved === 'en')) {
        switchLang(saved);
    } else {
        switchLang('ar'); // Default to Arabic
    }
}

// Initialize language on page load
initLanguage();