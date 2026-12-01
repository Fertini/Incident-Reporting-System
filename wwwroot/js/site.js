const backdrop = document.querySelector("[data-report-modal]");
const form = backdrop?.querySelector("form");
const submitButton = form?.querySelector('button[type="submit"]');
const submitLabel = form?.querySelector("[data-submit-label]");
const formError = form?.querySelector(".form-error");

const openModal = () => { // opening the incident report modal
    backdrop.hidden = false;
    document.body.style.overflow = "hidden";
    window.setTimeout(() => form.querySelector('input[name="IncidentTitle"]')?.focus());
};

const closeModal = () => { // closing the incident report modal
    backdrop.hidden = true;
    document.body.style.overflow = "";
    formError.textContent = "";
};

if (backdrop && form) {
    // side bar button and the top button in the header both open the modal
    document.querySelectorAll("[data-open-report]").forEach((button) =>
        button.addEventListener("click", (event) => {
            event.preventDefault();
            openModal();
        }),
    );
    document.querySelectorAll("[data-close-report]").forEach((button) =>
        button.addEventListener("click", closeModal),
    );
    backdrop.addEventListener("click", (event) => {
        if (event.target === backdrop) closeModal();
    });
    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && !backdrop.hidden) closeModal();
    });

    form.addEventListener("submit", async (event) => { // the site stays busy while the report is being validated and saved
        event.preventDefault();
        form.setAttribute("aria-busy", "true");
        submitButton.disabled = true;
        formError.textContent = "";

        try {
            const data = new FormData(form); // includes the antiforgery token
            const evidence = data.get("IncidentEvidence");
            if (evidence instanceof File && evidence.size === 0) data.delete("IncidentEvidence"); // no file chosen

            const response = await fetch(form.action, {
                method: "POST",
                body: data,
                headers: { Accept: "application/json" },
            });

            const result = await response.json().catch(() => ({}));
            if (!response.ok) throw new Error(result.error || "Unable to create the incident. Check the details and try again."); // fail

            submitButton.classList.add("success");
            submitLabel.innerHTML = '<i class="fa-solid fa-check"></i> Incident created'; // success
            window.setTimeout(() => {
                form.reset();
                closeModal();
                submitButton.classList.remove("success");
                submitLabel.textContent = "Create incident";
                window.location.href = result.redirect || window.location.href; // reloads page so that the new incident shows
            }, 1400);
        } catch (error) {
            formError.textContent = error.message;
        } finally {
            form.removeAttribute("aria-busy"); // removes the busy state of the web app
            submitButton.disabled = false;
        }
    });
}

// User Online / Offline Status and Automatic Logout
document.addEventListener("DOMContentLoaded", function () {
    const statusButton = document.getElementById("userStatusButton");
    const statusMenu = document.getElementById("userStatusMenu");
    const statusDot = document.getElementById("userStatusDot");
    const statusText = document.getElementById("userStatusText");
    const onlineButton = document.getElementById("setOnline");
    const offlineButton = document.getElementById("setOffline");
    const logoutForm = document.getElementById("automaticLogoutForm");

    if (!statusButton || !statusMenu || !logoutForm) return;

    const inactivityLimit = 10 * 60 * 1000;
    let lastActivity = Date.now();
    let isOffline = false;
    let logoutStarted = false;

    function updateStatus(offline) {
        isOffline = offline;

        statusText.textContent = offline ? "USER OFFLINE" : "USER ONLINE";
        statusButton.classList.toggle("user-offline", offline);
        statusDot.classList.toggle("offline-dot", offline);
        statusDot.classList.toggle("online-dot", !offline);
    }

    function closeStatusMenu() {
        statusMenu.hidden = true;
        statusButton.setAttribute("aria-expanded", "false");
    }

    function logoutUser() {
        if (logoutStarted) return;

        logoutStarted = true;
        updateStatus(true);
        closeStatusMenu();
        logoutForm.requestSubmit();
    }

    statusButton.addEventListener("click", function () {
        const opening = statusMenu.hidden;
        statusMenu.hidden = !opening;
        statusButton.setAttribute("aria-expanded", String(opening));
    });

    onlineButton?.addEventListener("click", function () {
        if (logoutStarted) return;

        lastActivity = Date.now();
        updateStatus(false);
        closeStatusMenu();
    });

    offlineButton?.addEventListener("click", logoutUser);

    document.addEventListener("click", function (event) {
        if (!statusButton.contains(event.target) &&
            !statusMenu.contains(event.target)) {
            closeStatusMenu();
        }
    });

    const activityEvents = [
        "mousemove",
        "mousedown",
        "keydown",
        "scroll",
        "touchstart",
        "click"
    ];

    activityEvents.forEach(function (eventName) {
        document.addEventListener(eventName, function () {
            if (logoutStarted) return;

            lastActivity = Date.now();
        }, { passive: true });
    });

    setInterval(function () {
        if (!logoutStarted &&
            Date.now() - lastActivity >= inactivityLimit) {
            logoutUser();
        }
    }, 5000);

    updateStatus(false);
});

