
const dashboard = document.querySelector(".nx-dashboard");

if (dashboard) {
    const refreshUrl = dashboard.dataset.refreshUrl;
    let refreshing = false;

    const get = (object, key) => {
        if (!object) return undefined;
        const pascal = key.charAt(0).toUpperCase() + key.slice(1);
        return object[key] ?? object[pascal];
    };

    const number = value => {
        const result = Number(value ?? 0);
        return Number.isFinite(result) ? result : 0;
    };

    const format = value => number(value).toLocaleString("en-EG");
    const money = value => "EGP " + number(value).toLocaleString("en-EG", { maximumFractionDigits: 0 });

    const setText = (id, value) => {
        const element = document.getElementById(id);
        if (element) element.textContent = value;
    };

    function updateCounts(data) {
        document.querySelectorAll("[data-count-key]").forEach(element => {
            const value = get(data, element.dataset.countKey);
            if (value !== undefined) element.textContent = format(value);
        });
        setText("totalRecords", format(get(data, "totalSampleRows")));
    }

    function updateFinancial(data) {
        const financial = get(data, "financial") || {};
        const current = number(get(financial, "currentMonthCollected"));
        const previous = number(get(financial, "previousMonthCollected"));

        setText("totalCollected", money(get(financial, "totalCollected")));
        setText("currentMonth", money(current));
        setText("outstandingAmount", money(get(financial, "outstandingAmount")));
        setText("overdueAmount", money(get(financial, "overdueAmount")));

        const change = previous === 0 ? null : (current - previous) / previous * 100;
        const message = change === null
            ? current > 0 ? "New collections this month" : "No previous-month collections"
            : `${Math.abs(change).toFixed(1)}% ${change >= 0 ? "increase" : "decrease"} vs previous month`;

        setText("monthChange", message);
    }

    function updateRevenue(items) {
        const chart = document.getElementById("revenueChart");
        if (!chart || !Array.isArray(items)) return;

        chart.replaceChildren();
        const max = Math.max(1, ...items.map(item => number(get(item, "revenue"))));

        items.forEach(item => {
            const revenue = number(get(item, "revenue"));
            const column = document.createElement("div");
            column.className = "nx-chart-column";

            const value = document.createElement("strong");
            value.textContent = format(revenue);

            const track = document.createElement("div");
            track.className = "nx-chart-track";

            const bar = document.createElement("span");
            bar.style.height = `${revenue / max * 100}%`;
            track.appendChild(bar);

            const label = document.createElement("small");
            label.textContent = get(item, "label") ?? "";

            column.append(value, track, label);
            chart.appendChild(column);
        });
    }

    function updateOccupancy(data) {
        const occupancy = get(data, "occupancy") || {};
        const rate = number(get(occupancy, "occupancyRate"));

        setText("occupancyRate", rate.toFixed(1) + "%");
        setText("occupiedUnits", format(get(occupancy, "occupiedUnits")));
        setText("availableUnits", format(get(occupancy, "availableUnits")));
        setText("reservedUnits", format(get(occupancy, "reservedUnits")));
        setText("totalUnits", format(get(occupancy, "totalUnits")));

        const bar = document.getElementById("occupancyBar");
        if (bar) bar.style.width = `${Math.max(0, Math.min(100, rate))}%`;
    }

    function updateTenants(items) {
        const body = document.getElementById("topTenantsBody");
        if (!body || !Array.isArray(items)) return;

        body.replaceChildren();

        if (items.length === 0) {
            const row = document.createElement("tr");
            const cell = document.createElement("td");
            cell.colSpan = 3;
            cell.textContent = "No active tenants found.";
            row.appendChild(cell);
            body.appendChild(row);
            return;
        }

        items.forEach(tenant => {
            const row = document.createElement("tr");
            [
                get(tenant, "tenantName"),
                get(tenant, "unitNumbers"),
                money(get(tenant, "monthlyRent"))
            ].forEach(value => {
                const cell = document.createElement("td");
                cell.textContent = value ?? "";
                row.appendChild(cell);
            });
            body.appendChild(row);
        });
    }

    async function refreshDashboard() {
        if (refreshing || document.hidden) return;
        if (!refreshUrl) {
            setText("refreshStatus", "Configuration error");
            return;
        }

        refreshing = true;
        setText("refreshStatus", "Updating...");

        try {
            const response = await fetch(refreshUrl, {
                method: "GET",
                credentials: "same-origin",
                cache: "no-store",
                headers: { Accept: "application/json" }
            });

            if (response.redirected) throw new Error("Your session may have expired.");
            if (!response.ok) throw new Error(`Server error: HTTP ${response.status}`);

            const contentType = response.headers.get("content-type") || "";
            if (!contentType.includes("application/json")) throw new Error("The server did not return JSON.");

            const data = await response.json();
            if (!data || typeof data !== "object") throw new Error("Invalid dashboard response.");

            updateCounts(data);
            updateFinancial(data);
            updateRevenue(get(data, "monthlyRevenue"));
            updateOccupancy(data);
            updateTenants(get(data, "topTenants"));

            setText("lastUpdated", new Date().toLocaleTimeString("en-EG", {
                hour: "2-digit", minute: "2-digit", hour12: true
            }));
            setText("refreshStatus", "Connected");

            const status = document.getElementById("refreshStatus");
            if (status) status.title = "";
        } catch (error) {
            console.error("NEXORA Dashboard Refresh Error:", error);
            setText("refreshStatus", "Connection error");

            const status = document.getElementById("refreshStatus");
            if (status) status.title = error.message;
        } finally {
            refreshing = false;
        }
    }

    refreshDashboard();
    window.setInterval(refreshDashboard, 30000);
    document.addEventListener("visibilitychange", () => {
        if (!document.hidden) refreshDashboard();
    });
}
