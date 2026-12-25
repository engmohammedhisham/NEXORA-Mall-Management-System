(() => {
    const root = document.documentElement;
    const savedTheme = localStorage.getItem("mall-theme");

    if (savedTheme === "light" || savedTheme === "dark") {
        root.setAttribute("data-theme", savedTheme);
    }

    const toast = document.querySelector("[data-toast-message]");
    let toastTimer;

    const showToast = (message) => {
        if (!toast) {
            return;
        }

        toast.textContent =
            window.NexoraLanguage?.translate(message) ?? message;

        toast.classList.add("show");

        clearTimeout(toastTimer);

        toastTimer = setTimeout(() => {
            toast.classList.remove("show");
        }, 2800);
    };

    document.querySelectorAll("[data-theme-toggle]").forEach((button) => {
        button.addEventListener("click", () => {
            const currentTheme = root.getAttribute("data-theme");

            const newTheme =
                currentTheme === "dark" ? "light" : "dark";

            root.setAttribute("data-theme", newTheme);

            localStorage.setItem("mall-theme", newTheme);
        });
    });

    document.querySelectorAll("[data-sidebar-toggle]").forEach((button) => {
        button.addEventListener("click", () => {
            if (window.innerWidth <= 850) {
                document.body.classList.toggle("sidebar-open");
            } else {
                document.body.classList.toggle("sidebar-collapsed");
            }
        });
    });

    document.querySelector("[data-sidebar-overlay]")?.addEventListener("click", () => {
        document.body.classList.remove("sidebar-open");
    });

    const searchInput = document.querySelector("[data-global-search]");

    const tables = Array.from(
        document.querySelectorAll("[data-search-table]")
    );

    const updateTables = () => {
        const searchText =
            searchInput?.value.trim().toLowerCase() || "";

        tables.forEach((table) => {
            const tableId = table.id;

            const filters = Array.from(
                document.querySelectorAll(
                    `[data-table-filter][data-target="${tableId}"]`
                )
            );

            const rows = Array.from(
                table.querySelectorAll("tbody tr")
            );

            rows.forEach((row) => {
                const rowText = row.textContent.toLowerCase();

                let visible = rowText.includes(searchText);

                filters.forEach((filter) => {
                    const column = Number(filter.dataset.column);

                    const selectedValue =
                        filter.value.toLowerCase();

                    const cellText =
                        row.cells[column]?.textContent
                            .trim()
                            .toLowerCase() || "";

                    if (
                        selectedValue &&
                        !cellText.includes(selectedValue)
                    ) {
                        visible = false;
                    }
                });

                row.hidden = !visible;
            });
        });
    };

    searchInput?.addEventListener("input", updateTables);

    document.querySelectorAll("[data-table-filter]").forEach((filter) => {
        filter.addEventListener("change", updateTables);
    });

    const demoModal = document.querySelector("[data-demo-modal]");

    const modalTitle = document.querySelector("[data-modal-title]");

    document.querySelectorAll("[data-toggle-panel]").forEach((button) => {
        button.addEventListener("click", () => {
            const panel = document.getElementById(
                button.dataset.togglePanel
            );

            if (panel) {
                panel.hidden = !panel.hidden;
            }
        });
    });

    document.querySelectorAll("[data-demo-action]").forEach((button) => {
        button.addEventListener("click", () => {
            const action =
                button.dataset.demoAction || "New Record";

            if (modalTitle) {
                modalTitle.textContent =
                    window.NexoraLanguage?.translate(action) ?? action;
            }

            if (demoModal) {
                demoModal.hidden = false;
            }
        });
    });

    document.querySelectorAll("[data-modal-close]").forEach((button) => {
        button.addEventListener("click", () => {
            if (demoModal) {
                demoModal.hidden = true;
            }
        });
    });

    document.querySelectorAll("[data-demo-notice]").forEach((button) => {
        button.addEventListener("click", () => {
            showToast(
                "You are viewing the Phase 1 demonstration interface."
            );
        });
    });

    document.querySelectorAll("[data-demo-form]").forEach((form) => {
        form.addEventListener("submit", (event) => {
            event.preventDefault();

            form.reset();

            if (
                demoModal &&
                form.closest("[data-demo-modal]")
            ) {
                demoModal.hidden = true;
            }

            showToast(
                "Demo form submitted. No data was saved to the database."
            );
        });
    });

    document.querySelectorAll("[data-print]").forEach((button) => {
        button.addEventListener("click", () => {
            window.print();
        });
    });

    document.querySelectorAll("[data-portal-enter]").forEach((button) => {
        button.addEventListener("click", () => {
            const selectedPortal =
                document.querySelector(
                    "input[name='portal']:checked"
                )?.value;

            if (selectedPortal === "tenant") {
                window.location.href = "/Tenant";
            } else {
                window.location.href = "/";
            }
        });
    });

    document.querySelectorAll(".portal-choice").forEach((choice) => {
        choice.addEventListener("click", () => {
            document.querySelectorAll(".portal-choice").forEach((item) => {
                item.classList.remove("selected");
            });

            choice.classList.add("selected");

            const radio = choice.querySelector(
                "input[type='radio']"
            );

            if (radio) {
                radio.checked = true;
            }
        });
    });

})();