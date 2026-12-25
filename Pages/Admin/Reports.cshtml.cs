using Mall_Mangement_System.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mall_Mangement_System.Pages.Admin;

public class ReportsModel : PageModel
{
    private readonly MallDatabase _database;

    public ReportsModel(MallDatabase database)
    {
        _database = database;
    }

    public int UnitCount { get; private set; }
    public int LeaseCount { get; private set; }
    public int InvoiceCount { get; private set; }
    public int TicketCount { get; private set; }
    public int ProductCount { get; private set; }
    public int SaleCount { get; private set; }
    public int OccupiedCount { get; private set; }
    public int ReservedCount { get; private set; }
    public int AvailableCount { get; private set; }
    public int OccupiedPercent { get; private set; }
    public int ReservedPercent { get; private set; }
    public int AvailablePercent { get; private set; }
    public int PaymentCount { get; private set; }
    public int PendingInvoiceCount { get; private set; }
    public int OverdueInvoiceCount { get; private set; }
    public int ActivePromotionCount { get; private set; }
    public int OpenTicketPercent { get; private set; }
    public int InProgressTicketPercent { get; private set; }
    public int ResolvedTicketPercent { get; private set; }

    public void OnGet()
    {
        var units = _database.GetUnits();
        var leases = _database.GetLeases();
        var invoices = _database.GetInvoices();
        var tickets = _database.GetTickets();
        var payments = _database.GetPayments();
        var products = _database.GetProducts();
        var sales = _database.GetSales();
        var promotions = _database.GetPromotions();

        UnitCount = units.Count;
        LeaseCount = leases.Count;
        InvoiceCount = invoices.Count;
        TicketCount = tickets.Count;
        ProductCount = products.Count;
        SaleCount = sales.Count;

        OccupiedCount = units.Count(item => item.Status == "Occupied");
        ReservedCount = units.Count(item => item.Status == "Reserved");
        AvailableCount = units.Count(item => item.Status == "Available");

        if (UnitCount > 0){
            OccupiedPercent = OccupiedCount * 100 / UnitCount;
            ReservedPercent = ReservedCount * 100 / UnitCount;
            AvailablePercent = AvailableCount * 100 / UnitCount;
        }

        PaymentCount = payments.Count;
        PendingInvoiceCount = invoices.Count(item => item.Status == "Pending");
        OverdueInvoiceCount = invoices.Count(item => item.Status == "Overdue");
        ActivePromotionCount = promotions.Count(item => item.Status == "Active");

        if (TicketCount > 0)
        {
            OpenTicketPercent = tickets.Count(item => item.Status == "Open") * 100 / TicketCount;
            InProgressTicketPercent = tickets.Count(item => item.Status == "In Progress") * 100 / TicketCount;
            ResolvedTicketPercent = tickets.Count(item => item.Status == "Resolved") * 100 / TicketCount;
        }
    }
}
