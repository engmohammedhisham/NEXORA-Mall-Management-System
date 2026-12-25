using System.Data;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class LeasingDatabase
{
    private readonly string _connectionString;

    public LeasingDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB")
            ?? throw new InvalidOperationException("Database connection is missing.");
    }

    public List<LeaseItem> GetLeases() => Read("""
        SELECT L.lease_id,L.unit_id,U.full_name,C.unit_number,L.start_date,
        L.end_date,L.monthly_rent,L.deposit_amount,L.status
        FROM LEASE_CONTRACT L
        JOIN [USER] U ON L.tenant_user_id=U.user_id
        JOIN COMMERCIAL_UNIT C ON L.unit_id=C.unit_id
        ORDER BY L.lease_id DESC
        """, r => new LeaseItem
    {
        LeaseId = (int)r["lease_id"],
        UnitId = (int)r["unit_id"],
        TenantName = r["full_name"].ToString()!,
        UnitNumber = r["unit_number"].ToString()!,
        StartDate = Convert.ToDateTime(r["start_date"]).ToString("yyyy-MM-dd"),
        EndDate = Convert.ToDateTime(r["end_date"]).ToString("yyyy-MM-dd"),
        MonthlyRent = Convert.ToDecimal(r["monthly_rent"]),
        DepositAmount = Convert.ToDecimal(r["deposit_amount"]),
        Status = r["status"].ToString()!
    });

    public List<LeaseTenantOption> GetTenants(int? currentId = null) => Read("""
        SELECT user_id,full_name FROM [USER]
        WHERE role='Store Manager/Tenant'
        AND (status='Active' OR user_id=@CurrentId)
        ORDER BY full_name
        """, r => new LeaseTenantOption
    {
        Id = (int)r["user_id"],
        Name = r["full_name"].ToString()!
    }, new SqlParameter("@CurrentId", SqlDbType.Int) { Value = (object?)currentId ?? DBNull.Value });

    public List<LeaseUnitOption> GetUnits(int? currentId = null) => Read("""
        SELECT unit_id,unit_number,base_rent,status FROM COMMERCIAL_UNIT
        WHERE status IN ('Available','Reserved') OR unit_id=@CurrentId
        ORDER BY unit_number
        """, r => new LeaseUnitOption
    {
        Id = (int)r["unit_id"],
        Number = r["unit_number"].ToString()!,
        Rent = r["base_rent"] == DBNull.Value ? 0 : Convert.ToDecimal(r["base_rent"]),
        Status = r["status"].ToString()!
    }, new SqlParameter("@CurrentId", SqlDbType.Int) { Value = (object?)currentId ?? DBNull.Value });

    public LeaseFormData? GetLease(int id)
    {
        using var c = Open();
        using var cmd = new SqlCommand("SELECT * FROM LEASE_CONTRACT WHERE lease_id=@Id", c);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new LeaseFormData
        {
            LeaseId = id,
            UnitId = (int)r["unit_id"],
            TenantUserId = (int)r["tenant_user_id"],
            StartDate = Convert.ToDateTime(r["start_date"]),
            EndDate = Convert.ToDateTime(r["end_date"]),
            MonthlyRent = Convert.ToDecimal(r["monthly_rent"]),
            DepositAmount = Convert.ToDecimal(r["deposit_amount"]),
            Status = r["status"].ToString()!
        };
    }
    public void AddLease(LeaseFormData x)
    {
        using var c = Open();
        using var t = c.BeginTransaction(IsolationLevel.Serializable);
        Validate(c, t, x, null);
        using var idCmd = new SqlCommand("SELECT ISNULL(MAX(lease_id),0)+1 FROM LEASE_CONTRACT WITH (UPDLOCK,HOLDLOCK)", c, t);
        var id = Convert.ToInt32(idCmd.ExecuteScalar());
        using var cmd = new SqlCommand("""
            INSERT INTO LEASE_CONTRACT
            (lease_id,unit_id,tenant_user_id,start_date,end_date,monthly_rent,deposit_amount,status)
            VALUES (@Id,@Unit,@Tenant,@Start,@End,@Rent,@Deposit,@Status)
            """, c, t);
        Parameters(cmd, x);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        cmd.ExecuteNonQuery();
        RefreshUnit(c, t, x.UnitId);
        t.Commit();
    }
    public void UpdateLease(LeaseFormData x)
    {
        using var c = Open();
        using var t = c.BeginTransaction(IsolationLevel.Serializable);
        int oldUnit, oldTenant;
        using (var old = new SqlCommand("SELECT unit_id,tenant_user_id FROM LEASE_CONTRACT WITH (UPDLOCK,HOLDLOCK) WHERE lease_id=@Id", c, t))
        {
            old.Parameters.Add("@Id", SqlDbType.Int).Value = x.LeaseId;
            using var r = old.ExecuteReader();
            if (!r.Read()) throw new InvalidOperationException("Contract not found.");
            oldUnit = (int)r["unit_id"];
            oldTenant = (int)r["tenant_user_id"];
        }
        Validate(c, t, x, (oldUnit, oldTenant));
        using var cmd = new SqlCommand("""
            UPDATE LEASE_CONTRACT SET unit_id=@Unit,tenant_user_id=@Tenant,
            start_date=@Start,end_date=@End,monthly_rent=@Rent,
            deposit_amount=@Deposit,status=@Status WHERE lease_id=@Id
            """, c, t);
        Parameters(cmd, x);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = x.LeaseId;
        cmd.ExecuteNonQuery();
        RefreshUnit(c, t, oldUnit);
        if (oldUnit != x.UnitId) RefreshUnit(c, t, x.UnitId);
        t.Commit();
    }
    private static void Validate(SqlConnection c, SqlTransaction t, LeaseFormData x, (int Unit, int Tenant)? old)
    {
        using var cmd = new SqlCommand("""
            SELECT
            (SELECT COUNT(*) FROM [USER] WHERE user_id=@Tenant
             AND role='Store Manager/Tenant' AND (status='Active' OR user_id=@OldTenant)) +
            (SELECT COUNT(*) FROM COMMERCIAL_UNIT WHERE unit_id=@Unit
             AND (status IN ('Available','Reserved') OR unit_id=@OldUnit))
            """, c, t);
        cmd.Parameters.Add("@Tenant", SqlDbType.Int).Value = x.TenantUserId;
        cmd.Parameters.Add("@Unit", SqlDbType.Int).Value = x.UnitId;
        cmd.Parameters.Add("@OldTenant", SqlDbType.Int).Value = old?.Tenant ?? -1;
        cmd.Parameters.Add("@OldUnit", SqlDbType.Int).Value = old?.Unit ?? -1;
        if (Convert.ToInt32(cmd.ExecuteScalar()) != 2)
            throw new InvalidOperationException("Select a valid tenant and available unit.");

        if (x.Status == "Active" || x.Status == "Pending")
        {
            using var overlap = new SqlCommand("""
                SELECT COUNT(*) FROM LEASE_CONTRACT WITH (UPDLOCK,HOLDLOCK)
                WHERE unit_id=@Unit AND lease_id<>@Id
                AND status IN ('Active','Pending')
                AND start_date<=@End AND end_date>=@Start
                """, c, t);
            overlap.Parameters.Add("@Unit", SqlDbType.Int).Value = x.UnitId;
            overlap.Parameters.Add("@Id", SqlDbType.Int).Value = x.LeaseId;
            overlap.Parameters.Add("@Start", SqlDbType.Date).Value = x.StartDate.Date;
            overlap.Parameters.Add("@End", SqlDbType.Date).Value = x.EndDate.Date;
            if (Convert.ToInt32(overlap.ExecuteScalar()) > 0)
                throw new InvalidOperationException("This unit already has an overlapping contract.");
        }
    }

    private static void RefreshUnit(SqlConnection c, SqlTransaction t, int id)
    {
        using var cmd = new SqlCommand("""
            UPDATE COMMERCIAL_UNIT SET status=
            CASE
            WHEN EXISTS(SELECT 1 FROM LEASE_CONTRACT WHERE unit_id=@Id
            AND status='Active' AND start_date<=GETDATE() AND end_date>=GETDATE())
            THEN 'Occupied'
            WHEN EXISTS(SELECT 1 FROM LEASE_CONTRACT WHERE unit_id=@Id
            AND status IN ('Active','Pending') AND end_date>=GETDATE())
            THEN 'Reserved'
            ELSE 'Available' END WHERE unit_id=@Id
            """, c, t);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        cmd.ExecuteNonQuery();
    }

    private SqlConnection Open()
    {
        var c = new SqlConnection(_connectionString);
        c.Open();
        return c;
    }

    private List<T> Read<T>(string sql, Func<SqlDataReader, T> map, SqlParameter? parameter = null)
    {
        using var c = Open();
        using var cmd = new SqlCommand(sql, c);
        if (parameter != null) cmd.Parameters.Add(parameter);
        using var r = cmd.ExecuteReader();
        var list = new List<T>();
        while (r.Read()) list.Add(map(r));
        return list;
    }

    private static void Parameters(SqlCommand c, LeaseFormData x)
    {
        c.Parameters.Add("@Unit", SqlDbType.Int).Value = x.UnitId;
        c.Parameters.Add("@Tenant", SqlDbType.Int).Value = x.TenantUserId;
        c.Parameters.Add("@Start", SqlDbType.Date).Value = x.StartDate.Date;
        c.Parameters.Add("@End", SqlDbType.Date).Value = x.EndDate.Date;
        var rent = c.Parameters.Add("@Rent", SqlDbType.Decimal);
        rent.Precision = 10; rent.Scale = 2; rent.Value = x.MonthlyRent;
        var deposit = c.Parameters.Add("@Deposit", SqlDbType.Decimal);
        deposit.Precision = 10; deposit.Scale = 2; deposit.Value = x.DepositAmount;
        c.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = x.Status;
    }
}

public class LeaseFormData
{
    public int LeaseId { get; set; }
    public int UnitId { get; set; }
    public int TenantUserId { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);
    public decimal MonthlyRent { get; set; }
    public decimal DepositAmount { get; set; }
    public string Status { get; set; } = "Active";
}

public class LeaseTenantOption
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class LeaseUnitOption
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public decimal Rent { get; set; }
    public string Status { get; set; } = "";
}
