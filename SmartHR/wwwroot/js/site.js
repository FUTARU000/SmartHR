// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// ---------------------------------------------------------------
// Dark mode switch (top bar). The choice is saved in the browser.
// ---------------------------------------------------------------
(function () {
    var root = document.documentElement;
    var button = document.getElementById("themeToggle");

    function updateButton() {
        if (!button) return;
        var dark = root.getAttribute("data-bs-theme") === "dark";
        var label = dark ? "Switch to light mode" : "Switch to dark mode";
        button.setAttribute("aria-label", label);
        button.setAttribute("title", label);
        button.setAttribute("aria-pressed", dark ? "true" : "false");
    }

    if (button) {
        button.addEventListener("click", function () {
            var next = root.getAttribute("data-bs-theme") === "dark" ? "light" : "dark";
            root.setAttribute("data-bs-theme", next);
            try { localStorage.setItem("smarthr-theme", next); } catch (e) { }
            updateButton();
        });
    }

    updateButton();
})();

// ---------------------------------------------------------------
// Highlight the current module in the sidebar.
// ---------------------------------------------------------------
(function () {
    var current = (window.location.pathname.split("/")[1] || "Home").toLowerCase();

    document.querySelectorAll(".sidebar-nav .nav-link-custom").forEach(function (link) {
        var target = (new URL(link.href, window.location.origin).pathname.split("/")[1] || "Home").toLowerCase();
        if (target === current) {
            link.classList.add("active");
            link.setAttribute("aria-current", "page");
        }
    });
})();

// ---------------------------------------------------------------
// Sidebar: keep its scroll position when another page opens,
// and make sure the current module is visible.
// ---------------------------------------------------------------
(function () {
    var sidebar = document.querySelector(".sidebar");
    if (!sidebar) return;

    var key = "smarthr-sidebar-scroll";
    try {
        var saved = parseInt(sessionStorage.getItem(key) || "", 10);
        if (!isNaN(saved)) sidebar.scrollTop = saved;
    } catch (e) { }

    var active = sidebar.querySelector(".nav-link-custom.active");
    if (active) {
        var top = active.offsetTop, bottom = top + active.offsetHeight;
        if (top < sidebar.scrollTop || bottom > sidebar.scrollTop + sidebar.clientHeight) {
            sidebar.scrollTop = top - sidebar.clientHeight / 3;
        }
    }

    function save() {
        try { sessionStorage.setItem(key, String(sidebar.scrollTop)); } catch (e) { }
    }
    window.addEventListener("pagehide", save);
    sidebar.addEventListener("click", save);
})();
