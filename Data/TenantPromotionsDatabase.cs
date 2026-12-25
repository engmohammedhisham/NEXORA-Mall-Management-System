using System.Data;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class TenantPromotionsDatabase
{
    private readonly string _connectionString;

    public TenantPromotionsDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB")
            ?? throw new InvalidOperationException("Database connection is missing.");
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public List<UnitItem> GetTenantUnits(int userId)
    {
        const string sql = """
            SELECT DISTINCT CU.unit_id, CU.floor_id, CU.unit_number,
            CU.unit_type, CU.area_sqm, CU.base_rent, CU.status, MF.floor_name
            FROM LEASE_CONTRACT LC
            JOIN COMMERCIAL_UNIT CU ON LC.unit_id=CU.unit_id
            LEFT JOIN MALL_FLOOR MF ON CU.floor_id=MF.floor_id
            WHERE LC.tenant_user_id=@UserId AND LC.status='Active'
            AND CAST(LC.start_date AS date)<=CAST(GETDATE() AS date)
            AND (LC.end_date IS NULL OR CAST(LC.end_date AS date)>=CAST(GETDATE() AS date))
            ORDER BY CU.unit_number;
            """;

        using var c = Open();
        using var q = new SqlCommand(sql, c);
        q.Parameters.AddWithValue("@UserId", userId);
        using var r = q.ExecuteReader();
        var list = new List<UnitItem>();

        while (r.Read())
            list.Add(new UnitItem
            {
                UnitId = Convert.ToInt32(r["unit_id"]),
                FloorId = Convert.ToInt32(r["floor_id"]),
                UnitNumber = Convert.ToString(r["unit_number"]) ?? "",
                UnitType = Convert.ToString(r["unit_type"]) ?? "",
                FloorName = Convert.ToString(r["floor_name"]) ?? "",
                AreaSqm = Convert.ToDecimal(r["area_sqm"]),
                BaseRent = Convert.ToDecimal(r["base_rent"]),
                Status = Convert.ToString(r["status"]) ?? ""
            });

        return list;
    }

    public List<PromotionItem> GetTenantPromotions(int userId)
    {
        const string sql = """
            SELECT P.promotion_id, CU.unit_number, U.full_name AS created_by,
            P.title, P.discount_type, P.discount_value, P.start_date, P.end_date,
            CASE WHEN P.end_date<CAST(GETDATE() AS date) THEN 'Expired'
                 WHEN P.start_date>CAST(GETDATE() AS date) THEN 'Upcoming'
                 ELSE 'Active' END AS display_status
            FROM PROMOTION P
            JOIN COMMERCIAL_UNIT CU ON P.unit_id=CU.unit_id
            JOIN [USER] U ON P.created_by_user_id=U.user_id
            WHERE EXISTS
            (SELECT 1 FROM LEASE_CONTRACT LC
             WHERE LC.unit_id=P.unit_id AND LC.tenant_user_id=@UserId
             AND LC.status='Active'
             AND CAST(LC.start_date AS date)<=CAST(GETDATE() AS date)
             AND (LC.end_date IS NULL OR CAST(LC.end_date AS date)>=CAST(GETDATE() AS date)))
            ORDER BY P.promotion_id DESC;
            """;

        using var c = Open();
        using var q = new SqlCommand(sql, c);
        q.Parameters.AddWithValue("@UserId", userId);
        using var r = q.ExecuteReader();
        var list = new List<PromotionItem>();

        while (r.Read())
            list.Add(new PromotionItem
            {
                PromotionId = Convert.ToInt32(r["promotion_id"]),
                UnitNumber = Convert.ToString(r["unit_number"]) ?? "",
                CreatedBy = Convert.ToString(r["created_by"]) ?? "",
                Title = Convert.ToString(r["title"]) ?? "",
                DiscountType = Convert.ToString(r["discount_type"]) ?? "",
                DiscountValue = Convert.ToDecimal(r["discount_value"]),
                StartDate = Convert.ToDateTime(r["start_date"]).ToString("yyyy-MM-dd"),
                EndDate = Convert.ToDateTime(r["end_date"]).ToString("yyyy-MM-dd"),
                Status = Convert.ToString(r["display_status"]) ?? ""
            });

        return list;
    }

    public void AddPromotion(int userId, int unitId, string title,
        string type, decimal value, DateTime start, DateTime end)
    {
        Validate(title, type, value, start, end);

        using var c = Open();
        using var t = c.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string check = """
                SELECT COUNT(*) FROM LEASE_CONTRACT
                WHERE tenant_user_id=@UserId AND unit_id=@UnitId
                AND status='Active'
                AND CAST(start_date AS date)<=CAST(GETDATE() AS date)
                AND (end_date IS NULL OR CAST(end_date AS date)>=CAST(GETDATE() AS date));
                """;

            using var checkCommand = new SqlCommand(check, c, t);
            checkCommand.Parameters.AddWithValue("@UserId", userId);
            checkCommand.Parameters.AddWithValue("@UnitId", unitId);

            if (Convert.ToInt32(checkCommand.ExecuteScalar()) == 0)
                throw new InvalidOperationException("Invalid leased unit.");

            using var idCommand = new SqlCommand(
                "SELECT ISNULL(MAX(promotion_id),0)+1 FROM PROMOTION WITH (UPDLOCK,HOLDLOCK)", c, t);

            int id = Convert.ToInt32(idCommand.ExecuteScalar());

            const string sql = """
                INSERT INTO PROMOTION
                (promotion_id,unit_id,created_by_user_id,title,discount_type,
                discount_value,start_date,end_date,status)
                VALUES (@Id,@UnitId,@UserId,@Title,@Type,@Value,@Start,@End,
                CASE WHEN @End<CAST(GETDATE() AS date) THEN 'Expired' ELSE 'Active' END);
                """;

            using var q = new SqlCommand(sql, c, t);
            q.Parameters.AddWithValue("@Id", id);
            q.Parameters.AddWithValue("@UnitId", unitId);
            q.Parameters.AddWithValue("@UserId", userId);
            AddFields(q, title, type, value, start, end);
            q.ExecuteNonQuery();
            t.Commit();
        }
        catch
        {
            t.Rollback();
            throw;
        }
    }

    public void UpdatePromotion(int userId, int id, string title,
        string type, decimal value, DateTime start, DateTime end)
    {
        Validate(title, type, value, start, end);

        const string sql = """
            UPDATE P SET title=@Title, discount_type=@Type, discount_value=@Value,
            start_date=@Start, end_date=@End,
            status=CASE WHEN @End<CAST(GETDATE() AS date) THEN 'Expired' ELSE 'Active' END
            FROM PROMOTION P
            WHERE P.promotion_id=@Id AND EXISTS
            (SELECT 1 FROM LEASE_CONTRACT LC
             WHERE LC.unit_id=P.unit_id AND LC.tenant_user_id=@UserId
             AND LC.status='Active'
             AND CAST(LC.start_date AS date)<=CAST(GETDATE() AS date)
             AND (LC.end_date IS NULL OR CAST(LC.end_date AS date)>=CAST(GETDATE() AS date)));
            """;

        using var c = Open();
        using var q = new SqlCommand(sql, c);
        q.Parameters.AddWithValue("@Id", id);
        q.Parameters.AddWithValue("@UserId", userId);
        AddFields(q, title, type, value, start, end);

        if (q.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Promotion not found or unit is not leased by you.");
    }

    public void DeletePromotion(int userId, int id)
    {
        const string sql = """
            DELETE P FROM PROMOTION P
            WHERE P.promotion_id=@Id AND EXISTS
            (SELECT 1 FROM LEASE_CONTRACT LC
             WHERE LC.unit_id=P.unit_id AND LC.tenant_user_id=@UserId
             AND LC.status='Active'
             AND CAST(LC.start_date AS date)<=CAST(GETDATE() AS date)
             AND (LC.end_date IS NULL OR CAST(LC.end_date AS date)>=CAST(GETDATE() AS date)));
            """;

        using var c = Open();
        using var q = new SqlCommand(sql, c);
        q.Parameters.AddWithValue("@Id", id);
        q.Parameters.AddWithValue("@UserId", userId);

        if (q.ExecuteNonQuery() == 0)
            throw new InvalidOperationException("Promotion not found or unit is not leased by you.");
    }

    private static void AddFields(SqlCommand q, string title, string type,
        decimal value, DateTime start, DateTime end)
    {
        q.Parameters.Add("@Title", SqlDbType.VarChar, 120).Value = title.Trim();
        q.Parameters.Add("@Type", SqlDbType.VarChar, 30).Value = type;
        var p = q.Parameters.Add("@Value", SqlDbType.Decimal);
        p.Precision = 18;
        p.Scale = 2;
        p.Value = value;
        q.Parameters.Add("@Start", SqlDbType.Date).Value = start.Date;
        q.Parameters.Add("@End", SqlDbType.Date).Value = end.Date;
    }

    private static void Validate(string title, string type, decimal value,
        DateTime start, DateTime end)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 120 ||
            (type != "Percentage" && type != "Fixed Amount") ||
            value <= 0 || (type == "Percentage" && value > 100) ||
            start.Date > end.Date)
            throw new InvalidOperationException("Enter valid promotion details.");
    }
}
