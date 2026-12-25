using System.Globalization;
using System.Reflection;
using Mall_Mangement_System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages;
[Authorize(Roles = "Mall Administrator")]
public class NotificationsModel : PageModel
{
    private readonly MallDatabase _database;
    public NotificationsModel(MallDatabase database)
    {
        _database = database;
    }

    public List<NotificationItem> Notifications { get; private set; } = new();

    public int UrgentCount =>
        Notifications.Count(x => x.Severity == "Urgent");

    public int WarningCount =>
        Notifications.Count(x => x.Severity == "Warning");

    public int SuccessCount =>
        Notifications.Count(x => x.Severity == "Success");

    public void OnGet()
    {
        Notifications = BuildNotifications();
    }

    public IActionResult OnGetSummary()
    {
        Response.Headers["Cache-Control"] = "no-store";

        var items = BuildNotifications();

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

    private List<NotificationItem> BuildNotifications()
    {
        var result = new List<NotificationItem>();
        var today = DateTime.Today;

        foreach (var invoice in _database.GetInvoices())
        {
            var status = ReadText(invoice, "Status");

            if (IsPaid(status))
                continue;

            var due = ReadDate(invoice, "DueDate", "Due_Date");

            if (!due.HasValue)
                continue;

            var id = ReadText(invoice, "InvoiceId", "InvoiceID", "Id");
            var unit = ReadText(invoice, "UnitNumber", "UnitNo", "UnitId");

            if (due.Value.Date < today)
            {
                Add(result, "Finance", "Overdue Invoice",
                    $"Invoice #{id} for Unit {unit} is overdue.",
                    due.Value, "Urgent", $"Invoice #{id}",
                    "/Admin/Finance");
            }
            else if (due.Value.Date <= today.AddDays(7))
            {
                Add(result, "Finance", "Invoice Due Soon",
                    $"Invoice #{id} for Unit {unit} is due soon.",
                    due.Value, "Warning", $"Invoice #{id}",
                    "/Admin/Finance");
            }
        }

        foreach (var ticket in _database.GetTickets())
        {
            var status = ReadText(ticket, "Status");

            if (status.Equals("Resolved", StringComparison.OrdinalIgnoreCase) ||
                status.Equals("Closed", StringComparison.OrdinalIgnoreCase))
                continue;

            if (string.IsNullOrWhiteSpace(status))
                continue;

            var id = ReadText(ticket, "TicketId", "TicketID", "Id");
            var unit = ReadText(ticket, "UnitNumber", "UnitNo", "UnitId");
            var priority = ReadText(ticket, "Priority", "Severity");
            var created = ReadDate(ticket, "CreatedAt", "CreatedDate")
                        ?? DateTime.Now;

            var urgent =
                priority.Equals("High", StringComparison.OrdinalIgnoreCase) ||
                priority.Equals("Urgent", StringComparison.OrdinalIgnoreCase);

            Add(result, "Maintenance", "Open Maintenance Request",
                $"Maintenance ticket #{id} for Unit {unit} is {status}.",
                created, urgent ? "Urgent" : "Warning",
                $"Ticket #{id}", "/Admin/Operations");
        }

        foreach (var lease in _database.GetLeases())
        {
            var status = ReadText(lease, "Status");

            if (!status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                continue;

            var endDate = ReadDate(lease, "EndDate", "ExpiryDate", "LeaseEndDate");

            if (!endDate.HasValue ||
                endDate.Value.Date < today ||
                endDate.Value.Date > today.AddDays(30))
                continue;

            var id = ReadText(lease, "LeaseId", "LeaseID", "Id");
            var unit = ReadText(lease, "UnitNumber", "UnitNo", "UnitId");

            Add(result, "Leasing", "Lease Expiry Approaching",
                $"Lease #{id} for Unit {unit} expires soon.",
                endDate.Value, "Warning", $"Contract #{id}",
                "/Admin/Leasing");
        }

        foreach (var product in _database.GetProducts())
        {
            var stock = ReadInt(product, "StockQuantity", "QuantityInStock", "Stock");
            var reorder = ReadInt(product, "ReorderLevel", "MinimumStock", "MinStock");

            if (!stock.HasValue || !reorder.HasValue || stock.Value > reorder.Value)
                continue;

            var id = ReadText(product, "ProductId", "ProductID", "Id");
            var name = ReadText(product, "ProductName", "Name");

            Add(result, "Inventory", "Low Stock Alert",
                $"Product {name} has low stock. Current quantity: {stock.Value}.",
                DateTime.Now, "Warning", $"Product #{id}",
                "/Admin/Retail");
        }

        foreach (var payment in _database.GetPayments())
        {
            var status = ReadText(payment, "PaymentStatus", "Status");

            if (!IsPaid(status) &&
                !status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase))
                continue;

            var id = ReadText(payment, "PaymentId", "PaymentID", "Id");
            var invoiceId = ReadText(payment, "InvoiceId", "InvoiceID");
            var date = ReadDate(payment, "PaymentDate", "PaidAt", "CreatedAt")
                       ?? DateTime.Now;

            Add(result, "Payments", "Payment Received",
                $"Payment #{id} for Invoice #{invoiceId} was received.",
                date, "Success", $"Payment #{id}",
                "/Admin/Finance");
        }

        return result
            .OrderByDescending(x => x.OccurredAt)
            .Take(100)
            .ToList();
    }

    private static object? ReadValue(object? source, params string[] names)
    {
        if (source == null)
            return null;

        foreach (var name in names)
        {
            var property = source.GetType().GetProperties(
                    BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p =>
                    p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (property == null)
                continue;

            try
            {
                return property.GetValue(source);
            }
            catch
            {
                return null;
            }
        }

        return null;
    }

    private static string ReadText(object? source, params string[] names)
    {
        return Convert.ToString(
            ReadValue(source, names),
            CultureInfo.InvariantCulture) ?? "";
    }

    private static int? ReadInt(object? source, params string[] names)
    {
        var value = ReadValue(source, names);

        if (value == null)
            return null;

        try
        {
            return Convert.ToInt32(value, CultureInfo.InvariantCulture);
        }
        catch
        {
            return null;
        }
    }

    private static DateTime? ReadDate(object? source, params string[] names)
    {
        var value = ReadValue(source, names);

        if (value == null)
            return null;

        if (value is DateTime date)
            return date;

        if (value is DateTimeOffset offset)
            return offset.LocalDateTime;

        var text = Convert.ToString(value, CultureInfo.InvariantCulture);

        if (DateTime.TryParse(text, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeLocal, out var parsed))
            return parsed;

        if (DateTime.TryParse(text, CultureInfo.CurrentCulture,
            DateTimeStyles.AssumeLocal, out parsed))
            return parsed;

        return null;
    }

    private static bool IsPaid(string status)
    {
        return status.Equals("Paid", StringComparison.OrdinalIgnoreCase) ||
               status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
               status.Equals("Success", StringComparison.OrdinalIgnoreCase) ||
               status.Equals("Successful", StringComparison.OrdinalIgnoreCase);
    }

    private static void Add(
        List<NotificationItem> items,
        string category,
        string title,
        string message,
        DateTime occurredAt,
        string severity,
        string reference,
        string targetPage)
    {
        var key = $"{category}|{reference}|{title}";

        if (items.Any(x => x.Key == key))
            return;

        items.Add(new NotificationItem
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

    public class NotificationItem
    {
        public string Key { get; set; } = "";
        public string Category { get; set; } = "";
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime OccurredAt { get; set; }
        public string Severity { get; set; } = "";
        public string Reference { get; set; } = "";
        public string TargetPage { get; set; } = "/Notifications";
    }
}
