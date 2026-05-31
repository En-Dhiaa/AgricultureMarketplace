function showToast(message, type) {

    const toast =
        document.createElement("div");

    toast.className =
        `toast ${type}`;

    let icon = "ℹ️";

    if (type === "success")
        icon = "✅";

    if (type === "error")
        icon = "❌";

    if (type === "warning")
        icon = "⚠️";

    toast.innerHTML =
        `${icon} ${message}`;

    document.body.appendChild(
        toast
    );

    setTimeout(() => {

        toast.classList.add(
            "show"
        );

    }, 100);

    setTimeout(() => {

        toast.remove();

    }, 4000);
}