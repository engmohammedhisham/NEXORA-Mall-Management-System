using System.Data;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class MallUnitsDatabase
{
    private readonly string _connectionString;
    public MallUnitsDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB")
            ?? throw new InvalidOperationException("Database connection is missing.");
    }
    public List<FloorItem> GetFloors() => Read(
        "SELECT floor_id, floor_name, floor_number, zone FROM MALL_FLOOR ORDER BY floor_number",
        r => new FloorItem
        {
            FloorId = Convert.ToInt32(r["floor_id"]),
            FloorName = Convert.ToString(r["floor_name"]) ?? "",
            FloorNumber = Convert.ToInt32(r["floor_number"]),
            Zone = Convert.ToString(r["zone"]) ?? ""
        });
    public List<UnitItem> GetUnits() => Read("""
        SELECT U.unit_id, U.floor_id, U.unit_number, U.unit_type, U.area_sqm,
               U.base_rent, U.status, F.floor_name
        FROM COMMERCIAL_UNIT U
        JOIN MALL_FLOOR F ON F.floor_id = U.floor_id
        ORDER BY U.unit_id
        """, r => new UnitItem
    {
        UnitId = Convert.ToInt32(r["unit_id"]),
        FloorId = Convert.ToInt32(r["floor_id"]),
        UnitNumber = Convert.ToString(r["unit_number"]) ?? "",
        UnitType = Convert.ToString(r["unit_type"]) ?? "",
        AreaSqm = r["area_sqm"] == DBNull.Value ? 0 : Convert.ToDecimal(r["area_sqm"]),
        BaseRent = r["base_rent"] == DBNull.Value ? 0 : Convert.ToDecimal(r["base_rent"]),
        Status = Convert.ToString(r["status"]) ?? "",
        FloorName = Convert.ToString(r["floor_name"]) ?? ""
    });
    public bool AddFloor(FloorItem item)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        var id = NextId(connection, transaction, "MALL_FLOOR", "floor_id");
        using var command = new SqlCommand(
            "INSERT INTO MALL_FLOOR (floor_id, floor_name, floor_number, zone) VALUES (@Id, @Name, @Number, @Zone)",
            connection, transaction);
        AddFloorParameters(command, item);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        var saved = command.ExecuteNonQuery() == 1;
        transaction.Commit();
        return saved;
    }
    public bool UpdateFloor(FloorItem item)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(
            "UPDATE MALL_FLOOR SET floor_name=@Name, floor_number=@Number, zone=@Zone WHERE floor_id=@Id", connection);
        AddFloorParameters(command, item);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = item.FloorId;
        return command.ExecuteNonQuery() == 1;
    }
    public bool DeleteFloor(int id) => ExecuteId("""
        DELETE FROM MALL_FLOOR WHERE floor_id=@Id
        AND NOT EXISTS (SELECT 1 FROM COMMERCIAL_UNIT WHERE floor_id=@Id)
        """, id);
    public bool AddUnit(int floorId, UnitItem item)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        var id = NextId(connection, transaction, "COMMERCIAL_UNIT", "unit_id");
        using var command = new SqlCommand("""
            INSERT INTO COMMERCIAL_UNIT
            (unit_id, floor_id, unit_number, unit_type, area_sqm, base_rent, status)
            VALUES (@Id, @FloorId, @Number, @Type, @Area, @Rent, @Status)
            """, connection, transaction);
        AddUnitParameters(command, floorId, item);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        var saved = command.ExecuteNonQuery() == 1;
        transaction.Commit();
        return saved;
    }
    public bool UpdateUnit(int floorId, UnitItem item)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand("""
            UPDATE COMMERCIAL_UNIT SET floor_id=@FloorId, unit_number=@Number,
            unit_type=@Type, area_sqm=@Area, base_rent=@Rent, status=@Status
            WHERE unit_id=@Id
            """, connection);
        AddUnitParameters(command, floorId, item);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = item.UnitId;
        return command.ExecuteNonQuery() == 1;
    }
    public bool DeleteUnit(int id) => ExecuteId("""
        DELETE FROM COMMERCIAL_UNIT WHERE unit_id=@Id
        AND NOT EXISTS (SELECT 1 FROM LEASE_CONTRACT WHERE unit_id=@Id)
        AND NOT EXISTS (SELECT 1 FROM MAINTENANCE_TICKET WHERE unit_id=@Id)
        AND NOT EXISTS (SELECT 1 FROM STORE_PRODUCT WHERE unit_id=@Id)
        AND NOT EXISTS (SELECT 1 FROM SALES_TRANSACTION WHERE unit_id=@Id)
        AND NOT EXISTS (SELECT 1 FROM PROMOTION WHERE unit_id=@Id)
        """, id);

    private SqlConnection OpenConnection()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }
    private List<T> Read<T>(string query, Func<SqlDataReader, T> map)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(query, connection);
        using var reader = command.ExecuteReader();
        var items = new List<T>();
        while (reader.Read()) items.Add(map(reader));
        return items;
    }
    private bool ExecuteId(string query, int id)
    {
        using var connection = OpenConnection();
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        return command.ExecuteNonQuery() == 1;
    }
    private static int NextId(SqlConnection connection, SqlTransaction transaction, string table, string column)
    {
        using var command = new SqlCommand($"SELECT ISNULL(MAX({column}), 0) + 1 FROM {table} WITH (UPDLOCK, HOLDLOCK)", connection, transaction);
        return Convert.ToInt32(command.ExecuteScalar());
    }
    private static void AddFloorParameters(SqlCommand command, FloorItem item)
    {
        command.Parameters.Add("@Name", SqlDbType.VarChar, 50).Value = item.FloorName.Trim();
        command.Parameters.Add("@Number", SqlDbType.Int).Value = item.FloorNumber;
        command.Parameters.Add("@Zone", SqlDbType.VarChar, 50).Value =
            string.IsNullOrWhiteSpace(item.Zone) ? DBNull.Value : item.Zone.Trim();
    }
    private static void AddUnitParameters(SqlCommand command, int floorId, UnitItem item)
    {
        command.Parameters.Add("@FloorId", SqlDbType.Int).Value = floorId;
        command.Parameters.Add("@Number", SqlDbType.VarChar, 15).Value = item.UnitNumber.Trim();
        command.Parameters.Add("@Type", SqlDbType.VarChar, 50).Value =
            string.IsNullOrWhiteSpace(item.UnitType) ? DBNull.Value : item.UnitType.Trim();
        var area = command.Parameters.Add("@Area", SqlDbType.Decimal);
        area.Precision = 8; area.Scale = 2; area.Value = item.AreaSqm;
        var rent = command.Parameters.Add("@Rent", SqlDbType.Decimal);
        rent.Precision = 10; rent.Scale = 2; rent.Value = item.BaseRent;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = item.Status;
    }
}
