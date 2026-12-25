namespace Mall_Mangement_System.Models;
public class FinancialOverview
{
    public decimal TotalCollected { get; set; }
    public decimal CurrentMonthCollected { get; set; }
    public decimal PreviousMonthCollected { get; set; }
    public decimal OutstandingAmount { get; set; }
    public decimal OverdueAmount { get; set; }
}
public class MonthlyRevenueItem
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string Label { get; set; } = "";
    public decimal Revenue { get; set; }
}
public class TopTenantItem
{
    public string TenantName { get; set; } = "";
    public string UnitNumbers { get; set; } = "";
    public decimal MonthlyRent { get; set; }
}
public class OccupancySummary
{
    public int TotalUnits { get; set; }
    public int OccupiedUnits { get; set; }
    public int AvailableUnits { get; set; }
    public int ReservedUnits { get; set; }
    public decimal OccupancyRate { get; set; }
}
