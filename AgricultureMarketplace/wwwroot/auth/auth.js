const API =
    "https://localhost:7144/api/auth";

function showToast(
    message,
    type = "success",
    title = ""
) {

    let container =
        document.querySelector(
            ".toast-container"
        );

    if (!container) {

        container =
            document.createElement("div");

        container.className =
            "toast-container";

        document.body.appendChild(
            container
        );
    }

    const icons = {

        success: "fa-check",

        error: "fa-xmark",

        warning: "fa-exclamation",

        info: "fa-info"
    };

    const titles = {

        success: "نجاح",

        error: "خطأ",

        warning: "تنبيه",

        info: "معلومة"
    };

    const toast =
        document.createElement("div");

    toast.className =
        `toast toast-${type}`;

    toast.innerHTML = `

        <div class="toast-icon">
            <i class="fas ${icons[type]}"></i>
        </div>

        <div class="toast-content">

            <div class="toast-title">
                ${title || titles[type]}
            </div>

            <div class="toast-message">
                ${message}
            </div>

        </div>

        <button class="toast-close">
            <i class="fas fa-xmark"></i>
        </button>

        <div class="toast-progress"></div>
    `;

    container.appendChild(toast);

    setTimeout(() => {

        toast.classList.add("show");

    }, 100);

    const removeToast = () => {

        toast.classList.remove("show");

        setTimeout(() => {

            toast.remove();

        }, 400);
    };

    toast.querySelector(".toast-close")
        .onclick = removeToast;

    setTimeout(removeToast, 4000);
}

function setLoading(button, loading) {

    if (loading) {

        button.disabled = true;

        button.dataset.original =
            button.innerHTML;

        button.innerHTML = `
            <i class="fas fa-spinner fa-spin"></i>
            جاري المعالجة...
        `;

    } else {

        button.disabled = false;

        button.innerHTML =
            button.dataset.original;
    }
}
async function register() {

    const btn =
        document.getElementById("registerBtn");

    const fullName =
        document.getElementById("fullName").value.trim();

    const email =
        document.getElementById("email").value.trim();

    const password =
        document.getElementById("password").value;

    const confirmPassword =
        document.getElementById("confirmPassword").value;

    if (fullName.length < 3) {

        showToast(
            "الاسم يجب أن يكون 3 أحرف على الأقل",
            "warning"
        );

        return;
    }

    if (!email.includes("@")) {

        showToast(
            "البريد الإلكتروني غير صحيح",
            "warning"
        );

        return;
    }

    if (password.length < 8) {

        showToast(
            "كلمة المرور يجب أن تكون 8 أحرف على الأقل",
            "warning"
        );

        return;
    }

    if (password !== confirmPassword) {

        showToast(
            "كلمتا المرور غير متطابقتين",
            "warning"
        );

        return;
    }

    // show loading state on the button
    setLoading(btn, true);

    try {

        const response =
            await fetch(
                `${API}/register`,
                {
                    method: "POST",

                    headers: {
                        "Content-Type":
                            "application/json"
                    },

                    body: JSON.stringify({
                        fullName,
                        email,
                        password
                    })
                });

        const data = await response.json();

        console.log(data);

        // Treat non-2xx responses as failures. Respect API response shape
        // whether it uses camelCase (success) or PascalCase (Success).
        const apiSuccess = (data && (data.success === true || data.Success === true));

        if (!response.ok || !apiSuccess) {

            showToast(
                (data && (data.message || data.Message)) || "فشل إنشاء الحساب",
                "error"
            );

            // restore button state
            setLoading(btn, false);

            return;
        }

        console.log("REGISTER RESPONSE");
        console.log(data);

        showToast(
            "تم إنشاء الحساب بنجاح",
            "success"
        );

        localStorage.setItem("verifyEmail", email);

        // stop loading and redirect to verification page
        setLoading(btn, false);

        setTimeout(() => {
            window.location.href = "/auth/verify.html";
        }, 1500);

    }
    catch (error) {

        console.error(error);

        showToast(
            "تعذر الاتصال بالخادم",
            "error"
        );

        setLoading(btn, false);
    }
}


async function login() {

    const btn =
        document.querySelector(".btn-primary");

    setLoading(btn, true);

    try {

        const email =
            document.getElementById("email").value;

        const password =
            document.getElementById("password").value;

        const response = await fetch(
            `${API}/login`,
            {
                method: "POST",

                headers: {
                    "Content-Type":
                        "application/json"
                },

                body: JSON.stringify({
                    email,
                    password
                })
            }
        );

        const data =
            await response.json();

        console.log(data);

        if (!response.ok) {

            showToast(
                data.message ||
                "فشل تسجيل الدخول",
                "error"
            );

            return;
        }

        const result =
            data.data || data;

        localStorage.setItem(
            "token",
            result.accessToken
        );

        localStorage.setItem(
            "refreshToken",
            result.refreshToken
        );

        showToast(
            "تم تسجيل الدخول",
            "success"
        );

        setTimeout(() => {

            const token =
                localStorage.getItem("token");

            const payload =
                JSON.parse(
                    atob(token.split('.')[1])
                );

            const role =
                payload[
                "http://schemas.microsoft.com/ws/2008/06/identity/claims/role"
                ];

            if (role === "Admin") {

                window.location.href =
                    "/admin/users.html";

            }
            else {

                window.location.href =
                    "/dashboard.html";
            }

        }, 1200);

    } catch (e) {

        console.error(e);

        showToast(
            "Server Error",
            "error"
        );

    } finally {

        setLoading(btn, false);
    }
}