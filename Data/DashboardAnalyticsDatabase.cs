using System.Globalization;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class DashboardAnalyticsDatabase
{
    private readonly string _connectionString;

    public DashboardAnalyticsDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB")
            ?? throw new InvalidOperationException("Database connection is missing.");
    }

    public (FinancialOverview Financial, List<MonthlyRevenueItem> Revenue, List<TopTenantItem> Tenants, OccupancySummary Occupancy) GetDashboardAnalytics()
    {
        const string query = """
            SET NOCOUNT ON;
            SELECT
                CAST(GETDATE() AS DATE) AS ReportDate,
                COALESCE(SUM(CASE WHEN payment_status = 'Completed' THEN amount ELSE 0 END), 0) AS TotalCollected,
                COALESCE(SUM(CASE WHEN payment_status = 'Completed'
                    AND payment_date >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                    AND payment_date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                    THEN amount ELSE 0 END), 0) AS CurrentMonth,
                COALESCE(SUM(CASE WHEN payment_status = 'Completed'
                    AND payment_date >= DATEADD(MONTH, -1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                    AND payment_date < DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)
                    THEN amount ELSE 0 END), 0) AS PreviousMonth
            FROM PAYMENT;
            SELECT
                COALESCE(SUM(CASE WHEN status = 'Unpaid' THEN total_amount ELSE 0 END), 0) AS Outstanding,
                COALESCE(SUM(CASE WHEN status = 'Unpaid'
                    AND due_date < CAST(GETDATE() AS DATE)
                    THEN total_amount ELSE 0 END), 0) AS Overdue
            FROM RENT_INVOICE;
            SELECT TOP 10
                U.full_name AS TenantName,
                STRING_AGG(CONVERT(nvarchar(max), CU.unit_number), ', ') AS UnitNumbers,
                SUM(LC.monthly_rent) AS MonthlyRent
            FROM LEASE_CONTRACT LC
            JOIN [USER] U ON LC.tenant_user_id = U.user_id
            JOIN COMMERCIAL_UNIT CU ON LC.unit_id = CU.unit_id
            WHERE LC.status = 'Active'
            GROUP BY U.user_id, U.full_name
            ORDER BY MonthlyRent DESC;
            SELECT
                COUNT(*) AS TotalUnits,
                SUM(CASE WHEN status = 'Occupied' THEN 1 ELSE 0 END) AS OccupiedUnits,
                SUM(CASE WHEN status = 'Available' THEN 1 ELSE 0 END) AS AvailableUnits,
                SUM(CASE WHEN status = 'Reserved' THEN 1 ELSE 0 END) AS ReservedUnits
            FROM COMMERCIAL_UNIT;
            SELECT
                YEAR(payment_date) AS RevenueYear,
                MONTH(payment_date) AS RevenueMonth,
                SUM(amount) AS Revenue
            FROM PAYMENT
            WHERE payment_status = 'Completed'
                AND payment_date >= DATEADD(MONTH, -11, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
                AND payment_date < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))
            GROUP BY YEAR(payment_date), MONTH(payment_date);
            """;

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);

        connection.Open();

        using var reader = command.ExecuteReader();

        var financial = new FinancialOverview();
        var reportDate = DateTime.Today;

        if (reader.Read())
        {
            reportDate = Convert.ToDateTime(reader["ReportDate"]);
            financial.TotalCollected = Money(reader, "TotalCollected");
            financial.CurrentMonthCollected = Money(reader, "CurrentMonth");
            financial.PreviousMonthCollected = Money(reader, "PreviousMonth");
        }

        if (reader.NextResult() && reader.Read())
        {
            financial.OutstandingAmount = Money(reader, "Outstanding");
            financial.OverdueAmount = Money(reader, "Overdue");
        }

        var tenants = new List<TopTenantItem>();

        if (reader.NextResult())
        {
            while (reader.Read())
            {
                tenants.Add(new TopTenantItem
                {
                    TenantName = Convert.ToString(reader["TenantName"]) ?? "",
                    UnitNumbers = Convert.ToString(reader["UnitNumbers"]) ?? "",
                    MonthlyRent = Money(reader, "MonthlyRent")
                });
            }
        }

        var occupancy = new OccupancySummary();

        if (reader.NextResult() && reader.Read())
        {
            occupancy.TotalUnits = Count(reader, "TotalUnits");
            occupancy.OccupiedUnits = Count(reader, "OccupiedUnits");
            occupancy.AvailableUnits = Count(reader, "AvailableUnits");
            occupancy.ReservedUnits = Count(reader, "ReservedUnits");

            if (occupancy.TotalUnits == 0)
            {
                occupancy.OccupancyRate = 0;
            }
            else
            {
                occupancy.OccupancyRate = Math.Round(
                    (decimal)occupancy.OccupiedUnits / occupancy.TotalUnits * 100, 1);
            }
        }

        var monthlyData = new Dictionary<(int Year, int Month), decimal>();

        if (reader.NextResult())
        {
            while (reader.Read())
            {
                var key = (Count(reader, "RevenueYear"), Count(reader, "RevenueMonth"));
                monthlyData[key] = Money(reader, "Revenue");
            }
        }

        var revenue = new List<MonthlyRevenueItem>();
        var firstMonth = new DateTime(reportDate.Year, reportDate.Month, 1).AddMonths(-11);

        for (var i = 0; i < 12; i++)
        {
            var date = firstMonth.AddMonths(i);
            monthlyData.TryGetValue((date.Year, date.Month), out var amount);

            revenue.Add(new MonthlyRevenueItem
            {
                Year = date.Year,
                Month = date.Month,
                Label = date.ToString("MMM yyyy", CultureInfo.InvariantCulture),
                Revenue = amount
            });
        }

        return (financial, revenue, tenants, occupancy);
    }

    private static decimal Money(SqlDataReader reader, string column)
    {
        if (reader[column] == DBNull.Value)
        {
            return 0;
        }
        else
        {
            return Convert.ToDecimal(reader[column]);
        }
    }

    private static int Count(SqlDataReader reader, string column)
    {
        if (reader[column] == DBNull.Value)
        {
            return 0;
        }
        else
        {
            return Convert.ToInt32(reader[column]);
        }
    }
}