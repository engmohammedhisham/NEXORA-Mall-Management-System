using System.Data;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class PeopleDatabase
{
    private readonly string _connectionString;

    public PeopleDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB")
            ?? throw new InvalidOperationException("Database connection is missing.");
    }

    public List<UserItem> GetUsers() => Read(
        "SELECT user_id, full_name, email, role, phone, status FROM [USER] ORDER BY user_id",
        r => new UserItem
        {
            UserId = Convert.ToInt32(r["user_id"]),
            FullName = Convert.ToString(r["full_name"]) ?? "",
            Email = Convert.ToString(r["email"]) ?? "",
            Role = Convert.ToString(r["role"]) ?? "",
            Phone = Convert.ToString(r["phone"]) ?? "",
            Status = Convert.ToString(r["status"]) ?? ""
        });

    public List<TechnicianItem> GetTechnicians() => Read(
        "SELECT technician_id, full_name, phone, specialization, status FROM TECHNICIAN ORDER BY technician_id",
        r => new TechnicianItem
        {
            TechnicianId = Convert.ToInt32(r["technician_id"]),
            FullName = Convert.ToString(r["full_name"]) ?? "",
            Phone = Convert.ToString(r["phone"]) ?? "",
            Specialization = Convert.ToString(r["specialization"]) ?? "",
            Status = Convert.ToString(r["status"]) ?? ""
        });

    public bool AddUser(UserItem user, string passwordHash)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        var id = NextId(connection, transaction, "[USER]", "user_id");

        using var command = new SqlCommand("""
            INSERT INTO [USER]
            (user_id, full_name, email, password_hash, role, phone, status)
            VALUES (@Id, @Name, @Email, @Password, @Role, @Phone, @Status)
            """, connection, transaction);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        UserParameters(command, user);
        command.Parameters.Add("@Password", SqlDbType.VarChar, 255).Value = passwordHash;

        var saved = command.ExecuteNonQuery() == 1;
        transaction.Commit();
        return saved;
    }

    public bool UpdateUser(UserItem user, string? passwordHash = null)
    {
        var query = string.IsNullOrWhiteSpace(passwordHash)
            ? """
              UPDATE [USER] SET full_name=@Name, email=@Email,
              role=@Role, phone=@Phone, status=@Status
              WHERE user_id=@Id
              """
            : """
              UPDATE [USER] SET full_name=@Name, email=@Email,
              password_hash=@Password, role=@Role, phone=@Phone,
              status=@Status WHERE user_id=@Id
              """;

        using var connection = Open();
        using var command = new SqlCommand(query, connection);

        UserParameters(command, user);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = user.UserId;

        if (!string.IsNullOrWhiteSpace(passwordHash))
            command.Parameters.Add("@Password", SqlDbType.VarChar, 255).Value = passwordHash;

        return command.ExecuteNonQuery() == 1;
    }

    public bool SetUserStatus(int id, string status)
    {
        ValidateStatus(status);

        using var connection = Open();
        using var command = new SqlCommand(
            "UPDATE [USER] SET status=@Status WHERE user_id=@Id",
            connection);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = status;

        return command.ExecuteNonQuery() == 1;
    }

    public bool AddTechnician(TechnicianItem technician)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        var id = NextId(connection, transaction, "TECHNICIAN", "technician_id");

        using var command = new SqlCommand("""
            INSERT INTO TECHNICIAN
            (technician_id, full_name, phone, specialization, status)
            VALUES (@Id, @Name, @Phone, @Specialization, @Status)
            """, connection, transaction);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        TechnicianParameters(command, technician);

        var saved = command.ExecuteNonQuery() == 1;
        transaction.Commit();
        return saved;
    }

    public bool UpdateTechnician(TechnicianItem technician)
    {
        using var connection = Open();
        using var command = new SqlCommand("""
            UPDATE TECHNICIAN SET full_name=@Name, phone=@Phone,
            specialization=@Specialization, status=@Status
            WHERE technician_id=@Id
            """, connection);

        TechnicianParameters(command, technician);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = technician.TechnicianId;

        return command.ExecuteNonQuery() == 1;
    }

    public bool SetTechnicianStatus(int id, string status)
    {
        ValidateStatus(status);

        using var connection = Open();
        using var command = new SqlCommand(
            "UPDATE TECHNICIAN SET status=@Status WHERE technician_id=@Id",
            connection);

        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = status;

        return command.ExecuteNonQuery() == 1;
    }

    private SqlConnection Open()
    {
        var connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private List<T> Read<T>(string query, Func<SqlDataReader, T> map)
    {
        using var connection = Open();
        using var command = new SqlCommand(query, connection);
        using var reader = command.ExecuteReader();

        var result = new List<T>();

        while (reader.Read())
            result.Add(map(reader));

        return result;
    }

    private static int NextId(
        SqlConnection connection,
        SqlTransaction transaction,
        string table,
        string column)
    {
        using var command = new SqlCommand(
            $"SELECT ISNULL(MAX({column}), 0) + 1 FROM {table} WITH (UPDLOCK, HOLDLOCK)",
            connection,
            transaction);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private static void UserParameters(SqlCommand command, UserItem user)
    {
        command.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = user.FullName.Trim();
        command.Parameters.Add("@Email", SqlDbType.VarChar, 120).Value = user.Email.Trim();
        command.Parameters.Add("@Role", SqlDbType.VarChar, 50).Value = user.Role;
        command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value =
            string.IsNullOrWhiteSpace(user.Phone) ? DBNull.Value : user.Phone.Trim();
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = user.Status;
    }

    private static void TechnicianParameters(SqlCommand command, TechnicianItem technician)
    {
        command.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = technician.FullName.Trim();
        command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value =
            string.IsNullOrWhiteSpace(technician.Phone) ? DBNull.Value : technician.Phone.Trim();
        command.Parameters.Add("@Specialization", SqlDbType.VarChar, 60).Value = technician.Specialization;
        command.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = technician.Status;
    }

    private static void ValidateStatus(string status)
    {
        if (status != "Active" && status != "Inactive")
            throw new ArgumentException("Invalid status.");
    }
}
