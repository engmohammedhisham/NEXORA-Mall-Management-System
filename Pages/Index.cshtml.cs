using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages;
[Authorize(Roles = "Mall Administrator")]
public class IndexModel : PageModel
{
    private readonly MallDatabase _database;
    private readonly DashboardAnalyticsDatabase _analyticsDatabase;

    public IndexModel(MallDatabase database, DashboardAnalyticsDatabase analyticsDatabase)
    {
        _database = database;
        _analyticsDatabase = analyticsDatabase;
    }

    public int CommercialUnitCount { get; private set; }
    public int FloorCount { get; private set; }
    public int LeaseContractCount { get; private set; }
    public int RentInvoiceCount { get; private set; }
    public int MaintenanceTicketCount { get; private set; }
    public int UserCount { get; private set; }
    public int TechnicianCount { get; private set; }
    public int PaymentCount { get; private set; }
    public int UtilityReadingCount { get; private set; }
    public int ProductCount { get; private set; }
    public int SaleCount { get; private set; }
    public int PromotionCount { get; private set; }
    public int TotalSampleRows { get; private set; }

    public FinancialOverview Financial { get; private set; } = new();
    public List<MonthlyRevenueItem> MonthlyRevenue { get; private set; } = new();
    public List<TopTenantItem> TopTenants { get; private set; } = new();
    public OccupancySummary Occupancy { get; private set; } = new();
    public void OnGet()
    {
        LoadDashboardData();
    }
    public IActionResult OnGetAnalytics()
    {
        Response.Headers["Cache-Control"] = "no-store, no-cache, must-revalidate";
        LoadDashboardData();
        return new JsonResult(new
        {
            CommercialUnitCount,
            FloorCount,
            LeaseContractCount,
            RentInvoiceCount,
            MaintenanceTicketCount,
            UserCount,
            TechnicianCount,
            PaymentCount,
            UtilityReadingCount,
            ProductCount,
            SaleCount,
            PromotionCount,
            TotalSampleRows,
            Financial,
            MonthlyRevenue,
            TopTenants,
            Occupancy
        });
    }
    private void LoadDashboardData()
    {
        var data = _database.GetDashboardCounts();
        CommercialUnitCount = data.CommercialUnitCount;
        FloorCount = data.FloorCount;
        LeaseContractCount = data.LeaseContractCount;
        RentInvoiceCount = data.RentInvoiceCount;
        MaintenanceTicketCount = data.MaintenanceTicketCount;
        UserCount = data.UserCount;
        TechnicianCount = data.TechnicianCount;
        PaymentCount = data.PaymentCount;
        UtilityReadingCount = data.UtilityReadingCount;
        ProductCount = data.ProductCount;
        SaleCount = data.SaleCount;
        PromotionCount = data.PromotionCount;
        TotalSampleRows = data.TotalSampleRows;
        var analytics = _analyticsDatabase.GetDashboardAnalytics();
        Financial = analytics.Financial;
        MonthlyRevenue = analytics.Revenue;
        TopTenants = analytics.Tenants;
        Occupancy = analytics.Occupancy;
    }
}
