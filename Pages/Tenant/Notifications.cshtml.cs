using System.Globalization;
using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mall_Mangement_System.Pages.Tenant;

[Authorize(Roles = "Store Manager/Tenant")]
public class TenantNotificationsModel : PageModel
{
    private readonly MallDatabase _database;

    public TenantNotificationsModel(MallDatabase database)
    {
        _database = database;
    }

    public List<TenantNotificationItem> Notifications { get; private set; } = new();

    public int UrgentCount =>
        Notifications.Count(x => x.Severity == "Urgent");

    public int WarningCount =>
        Notifications.Count(x => x.Severity == "Warning");

    public int SuccessCount =>
        Notifications.Count(x => x.Severity == "Success");

    private int? GetTenantUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(value, out int userId) && userId > 0)
            return userId;

        return null;
    }

    public IActionResult OnGet()
    {
        var tenantUserId = GetTenantUserId();

        if (!tenantUserId.HasValue)
            return Forbid();

        Notifications = BuildNotifications(tenantUserId.Value);

        return Page();
    }

    public IActionResult OnGetSummary()
    {
        var tenantUserId = GetTenantUserId();

        if (!tenantUserId.HasValue)
            return Forbid();

        Response.Headers["Cache-Control"] =
            "no-store, no-cache, must-revalidate";

        var items = BuildNotifications(tenantUserId.Value);

        return new JsonResult(new
        {
            total = items.Count,

            notifications = items.Select(x => new
            {
                key = x.Key,
                category = x.Category,
                title = x.Title,
                message = x.Message,
                occurredAt = x.OccurredAt.ToString("O"),
                severity = x.Severity,
                reference = x.Reference,
                targetPage = x.TargetPage
            })
        });
    }

    private List<TenantNotificationItem> BuildNotifications(int tenantUserId)
    {
        var result = new List<TenantNotificationItem>();

        var today = DateTime.Today;


        var invoices = _database.GetTenantInvoices(tenantUserId);

        foreach (var invoice in invoices)
        {
            if (IsPaid(invoice.Status))
                continue;

            var dueDate = ParseDate(invoice.DueDate);

            var isOverdue =
                invoice.Status.Equals(
                    "Overdue",
                    StringComparison.OrdinalIgnoreCase)
                ||
                (dueDate.HasValue && dueDate.Value.Date < today);

            if (isOverdue)
            {
                Add(
                    result,
                    "Finance",
                    "Overdue Rent Invoice",
                    $"Your invoice #{invoice.InvoiceId} for Unit {invoice.UnitNumber} is overdue.",
                    dueDate ?? today,
                    "Urgent",
                    $"Invoice #{invoice.InvoiceId}",
                    "/Tenant/Invoices"
                );
            }
            else if (dueDate.HasValue &&
                     dueDate.Value.Date <= today.AddDays(7))
            {
                Add(
                    result,
                    "Finance",
                    "Rent Payment Due Soon",
                    $"Your invoice #{invoice.InvoiceId} is due on {invoice.DueDate}.",
                    dueDate.Value,
                    "Warning",
                    $"Invoice #{invoice.InvoiceId}",
                    "/Tenant/Invoices"
                );
            }
        }


        var tickets = _database.GetTenantTickets(tenantUserId);

        foreach (var ticket in tickets)
        {
            if (string.IsNullOrWhiteSpace(ticket.Status))
                continue;

            var status = ticket.Status.Trim();

            var isResolved =
                status.Equals("Resolved", StringComparison.OrdinalIgnoreCase)
                ||
                status.Equals("Closed", StringComparison.OrdinalIgnoreCase)
                ||
                status.Equals("Completed", StringComparison.OrdinalIgnoreCase);

            var isUrgent =
                ticket.Priority.Equals("High", StringComparison.OrdinalIgnoreCase)
                ||
                ticket.Priority.Equals("Urgent", StringComparison.OrdinalIgnoreCase);

            var severity = isResolved
                ? "Success"
                : isUrgent ? "Urgent" : "Warning";

            var title = isResolved
                ? "Maintenance Request Completed"
                : "Maintenance Request Update";

            var message =
                $"Your request #{ticket.TicketId} ({ticket.Title}) is currently {status}.";

            Add(
                result,
                "Maintenance",
                title,
                message,
                ParseDate(ticket.CreatedAt) ?? today,
                severity,
                $"Ticket #{ticket.TicketId}",
                "/Tenant/Maintenance"
            );
        }


        var lease = _database.GetTenantLease(tenantUserId);

        if (lease.LeaseId > 0 &&
            lease.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
        {
            var endDate = ParseDate(lease.EndDate);

            if (endDate.HasValue)
            {
                if (endDate.Value.Date < today)
                {
                    Add(
                        result,
                        "Leasing",
                        "Lease Expired",
                        $"Your lease contract for Unit {lease.UnitNumber} has expired.",
                        endDate.Value,
                        "Urgent",
                        $"Contract #{lease.LeaseId}",
                        "/Tenant/Lease"
                    );
                }
                else if (endDate.Value.Date <= today.AddDays(30))
                {
                    Add(
                        result,
                        "Leasing",
                        "Lease Expiry Approaching",
                        $"Your lease for Unit {lease.UnitNumber} expires on {lease.EndDate}.",
                        endDate.Value,
                        "Warning",
                        $"Contract #{lease.LeaseId}",
                        "/Tenant/Lease"
                    );
                }
            }
        }


        var products = _database.GetTenantProducts(tenantUserId);

        foreach (var product in products)
        {
            if (product.StockQuantity > product.ReorderLevel)
                continue;

            Add(
                result,
                "Inventory",
                "Low Stock Alert",
                $"Product {product.ProductName} has only {product.StockQuantity} items remaining.",
                today,
                "Warning",
                $"Product #{product.ProductId}",
                "/Tenant/Store"
            );
        }


        var payments = _database.GetTenantPayments(tenantUserId);

        foreach (var payment in payments)
        {
            if (!IsPaid(payment.PaymentStatus) &&
                !payment.PaymentStatus.Equals(
                    "Confirmed",
                    StringComparison.OrdinalIgnoreCase))
                continue;

            Add(
                result,
                "Payments",
                "Payment Received",
                $"Your payment of {payment.Amount:N2} EGP for Invoice #{payment.InvoiceId} was received.",
                ParseDate(payment.PaymentDate) ?? today,
                "Success",
                $"Payment #{payment.PaymentId}",
                "/Tenant/Invoices"
            );
        }

     

        var promotions = _database.GetTenantPromotions(tenantUserId);

        foreach (var promotion in promotions)
        {
            if (!promotion.Status.Equals(
                "Active",
                StringComparison.OrdinalIgnoreCase))
                continue;

            var endDate = ParseDate(promotion.EndDate);

            if (!endDate.HasValue)
                continue;

            if (endDate.Value.Date < today ||
                endDate.Value.Date > today.AddDays(7))
                continue;

            Add(
                result,
                "Promotions",
                "Promotion Ending Soon",
                $"Your promotion '{promotion.Title}' will end on {promotion.EndDate}.",
                endDate.Value,
                "Warning",
                $"Promotion #{promotion.PromotionId}",
                "/Tenant/Promotions"
            );
        }

        return result
            .OrderByDescending(x => x.OccurredAt)
            .Take(100)
            .ToList();
    }

    private static DateTime? ParseDate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        if (DateTime.TryParse(
            value,
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeLocal,
            out var date))
            return date;

        if (DateTime.TryParse(
            value,
            CultureInfo.CurrentCulture,
            DateTimeStyles.AssumeLocal,
            out date))
            return date;

        return null;
    }

    private static bool IsPaid(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return false;

        return status.Equals("Paid", StringComparison.OrdinalIgnoreCase)
            || status.Equals("Completed", StringComparison.OrdinalIgnoreCase)
            || status.Equals("Success", StringComparison.OrdinalIgnoreCase)
            || status.Equals("Successful", StringComparison.OrdinalIgnoreCase);
    }

    private static void Add(
        List<TenantNotificationItem> items,
        string category,
        string title,
        string message,
        DateTime occurredAt,
        string severity,
        string reference,
        string targetPage)
    {
        var key = $"{category}|{reference}|{title}|{message}";

        if (items.Any(x => x.Key == key))
            return;

        items.Add(new TenantNotificationItem
        {
            Key = key,
            Category = category,
            Title = title,
            Message = message,
            OccurredAt = occurredAt,
            Severity = severity,
            Reference = reference,
            TargetPage = targetPage
        });
    }

    public class TenantNotificationItem
    {
        public string Key { get; set; } = "";
        public string Category { get; set; } = "";
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime OccurredAt { get; set; }
        public string Severity { get; set; } = "";
        public string Reference { get; set; } = "";
        public string TargetPage { get; set; } = "";
    }
}
