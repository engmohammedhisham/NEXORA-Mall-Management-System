
(() => {
    "use strict";

    const ROOT = "[data-nexora-notifications]";

    function roots() {
        return [...document.querySelectorAll(ROOT)];
    }

    function readState(root) {
        try {
            const key = "nexora-notifications-read-" +
                (root.dataset.userId || "user");

            return new Set(JSON.parse(localStorage.getItem(key) || "[]"));
        } catch {
            return new Set();
        }
    }

    function saveState(root, state) {
        try {
            const key = "nexora-notifications-read-" +
                (root.dataset.userId || "user");

            localStorage.setItem(
                key,
                JSON.stringify([...state].slice(-500))
            );
        } catch { }
    }

    function safeUrl(url) {
        if (typeof url !== "string") return "/";

        if (!url.startsWith("/") || url.startsWith("//"))
            return "/";

        return url;
    }

    function emptyMessage(root, message) {
        const list = root.querySelector("[data-notification-preview]");
        if (!list) return;

        list.replaceChildren();

        const div = document.createElement("div");
        div.className = "nexora-notification-empty";
        div.textContent = message;

        list.appendChild(div);
    }

    function updateCounter(root) {
        const badge = root.querySelector("[data-notification-count]");

        if (!badge) return;

        const items = root._notifications || [];
        const read = readState(root);

        const unread = items.filter(x => !read.has(x.key));

        badge.textContent = unread.length > 99
            ? "99+"
            : String(unread.length);

        badge.hidden = unread.length === 0;
    }

    function render(root) {
        const list = root.querySelector("[data-notification-preview]");

        if (!list) return;

        const items = root._notifications || [];
        const read = readState(root);

        list.replaceChildren();

        if (!items.length) {
            emptyMessage(root, "No notifications available.");
            updateCounter(root);
            return;
        }

        items.slice(0, 8).forEach(item => {

            const link = document.createElement("a");

            link.className = "nexora-notification-item";
            link.href = safeUrl(item.targetPage);
            link.dataset.notificationKey = item.key;

            if (read.has(item.key))
                link.classList.add("is-read");

            const marker = document.createElement("span");

            marker.className = "nexora-notification-marker";
            marker.classList.add(
                "severity-" +
                String(item.severity || "info").toLowerCase()
            );

            const content = document.createElement("span");
            content.className = "nexora-notification-item-content";

            const title = document.createElement("strong");
            title.textContent = item.title || "";

            const message = document.createElement("small");
            message.textContent = item.message || "";

            const date = document.createElement("small");
            date.textContent = new Date(item.occurredAt).toLocaleString();

            content.append(title, message, date);
            link.append(marker, content);

            list.appendChild(link);
        });

        updateCounter(root);
    }

    async function load(root) {
        if (root._loading) return root._loading;

        const url = root.dataset.summaryUrl;

        if (!url) {
            emptyMessage(root, "Notification URL is missing.");
            return;
        }

        root._loading = (async () => {

            try {
                const response = await fetch(url, {
                    method: "GET",
                    credentials: "same-origin",
                    cache: "no-store",
                    headers: {
                        "Accept": "application/json"
                    }
                });

                if (!response.ok)
                    throw new Error("HTTP " + response.status);

                const data = await response.json();

                root._notifications = Array.isArray(data.notifications)
                    ? data.notifications
                    : [];

                render(root);

                const summary = root.querySelector(
                    "[data-notification-summary]"
                );

                if (summary) {
                    summary.textContent =
                        root._notifications.length + " notifications";
                }

            } catch (error) {
                console.error("NEXORA notifications:", error);

                emptyMessage(
                    root,
                    "Unable to load notifications. Please refresh."
                );

            } finally {
                root._loading = null;
            }

        })();

        return root._loading;
    }

    function openMenu(root) {
        const menu = root.querySelector("[data-notification-menu]");
        const bell = root.querySelector("[data-notification-bell]");

        if (!menu || !bell) return;

        menu.hidden = false;
        bell.setAttribute("aria-expanded", "true");

        load(root);
    }

    function closeMenu(root) {
        const menu = root.querySelector("[data-notification-menu]");
        const bell = root.querySelector("[data-notification-bell]");

        if (!menu || !bell) return;

        menu.hidden = true;
        bell.setAttribute("aria-expanded", "false");
    }

    function markOneRead(root, key) {
        if (!root || !key) return;

        const state = readState(root);

        state.add(key);

        saveState(root, state);
        render(root);
    }

    function markAllRead(root) {
        if (!root) return;

        const state = readState(root);

        (root._notifications || []).forEach(item => {
            state.add(item.key);
        });

        saveState(root, state);
        render(root);
    }

    document.addEventListener("click", event => {

        const bell = event.target.closest("[data-notification-bell]");

        if (bell) {
            event.preventDefault();

            const root = bell.closest(ROOT);
            const menu = root?.querySelector("[data-notification-menu]");

            if (!root || !menu) return;

            if (menu.hidden)
                openMenu(root);
            else
                closeMenu(root);

            return;
        }

        const markAll = event.target.closest(
            "[data-mark-all-notifications-read]"
        );

        if (markAll) {
            event.preventDefault();

            const root = markAll.closest(ROOT);

            if (root)
                markAllRead(root);

            return;
        }

        const notification = event.target.closest(
            "[data-notification-key]"
        );

        if (notification) {
            const root = notification.closest(ROOT) || roots()[0];

            if (root)
                markOneRead(root, notification.dataset.notificationKey);

            return;
        }

        roots().forEach(root => {
            if (!root.contains(event.target))
                closeMenu(root);
        });
    });

    document.addEventListener("keydown", event => {
        if (event.key === "Escape") {
            roots().forEach(closeMenu);
        }
    });

    function init() {
        roots().forEach(root => {

            if (root.dataset.initialized === "true")
                return;

            root.dataset.initialized = "true";

            load(root);
            updateCounter(root);

            window.setInterval(() => load(root), 60000);
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }

    window.NexoraNotifications = {
        refresh() {
            return Promise.all(roots().map(load));
        }
    };

})();
