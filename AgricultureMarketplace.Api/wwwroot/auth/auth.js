const API =
    "https://localhost:7144/api/auth";

function (message, type = "success") {

    const toast =
        document.createElement("div");

    toast.className =
        `toast toast-${type}`;

    toast.innerHTML = `
        <i class="fas fa-${type === "success"
            ? "check-circle"
            : "times-circle"
        }"></i>

        <span>${message}</span>
    `;

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.classList.add("show");
    }, 100);

    setTimeout(() => {

        toast.classList.remove("show");

        setTimeout(() => {
            toast.remove();
        }, 300);

    }, 3000);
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
        document.querySelector(".btn-success");

    setLoading(btn, true);

    try {

        const fullName =
            document.getElementById("fullName").value;

        const email =
            document.getElementById("email").value;

        const password =
            document.getElementById("password").value;

        const confirmPassword =
            document.getElementById("confirmPassword").value;

        if (
            !fullName ||
            !email ||
            !password
        ) {

            (
                "املأ جميع الحقول",
                "error"
            );

            return;
        }

        if (password !== confirmPassword) {

            (
                "كلمات المرور غير متطابقة",
                "error"
            );

            return;
        }

        const response = await fetch(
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
            }
        );

        const data =
            await response.json();

        if (!response.ok) {

            (
                data.message ||
                "فشل التسجيل",
                "error"
            );

            return;
        }

        (
            "تم إنشاء الحساب",
            "success"
        );

        localStorage.setItem(
            "verifyEmail",
            email
        );

        setTimeout(() => {

            window.location.href =
                "/auth/verify.html";

        }, 1500);

    } catch (e) {

        console.error(e);

        (
            "Server Error",
            "error"
        );

    } finally {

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
            let errorMessage =
                "فشل تسجيل الدخول";

            const msg =
                data.message || "";

            if (msg.includes("EMAIL_NOT_VERIFIED")) {

                errorMessage =
                    "يجب تفعيل البريد الإلكتروني أولاً";

            }
            else if (msg.includes("INVALID_EMAIL")) {

                errorMessage =
                    "البريد الإلكتروني غير صحيح";

            }
            else if (msg.includes("WRONG_PASSWORD")) {

                errorMessage =
                    "كلمة المرور غير صحيحة";
            }

            showToast(errorMessage, "error");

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

        (
            "تم تسجيل الدخول",
            "success"
        );

        setTimeout(() => {

            window.location.href =
                "/dashboard.html";

        }, 1200);

    } catch (e) {

        console.error(e);

        (
            "Server Error",
            "error"
        );

    } finally {

        setLoading(btn, false);
    }
}