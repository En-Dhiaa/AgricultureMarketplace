function parseJwt(token) {

    try {

        return JSON.parse(
            atob(
                token.split('.')[1]
            )
        );

    } catch {

        return null;
    }
}

function getCurrentUser() {

    const token =
        localStorage.getItem("token");

    if (!token)
        return null;

    return parseJwt(token);
}

function getRole() {

    const user =
        getCurrentUser();

    if (!user)
        return null;

    return user.role ||
        user["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"];
}

function requireLogin() {

    const token =
        localStorage.getItem("token");

    if (!token) {

        window.location.href =
            "/auth/login.html";

        return false;
    }

    return true;
}

function requireAdmin() {

    const role =
        getRole();

    if (role !== "Admin") {

        alert(
            "Access Denied"
        );

        window.location.href =
            "/dashboard.html";

        return false;
    }

    return true;
}