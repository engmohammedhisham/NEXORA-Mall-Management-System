using System.Data;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class AuthenticationDatabase
{
    private readonly string _connectionString;
    public AuthenticationDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB")
            ?? throw new InvalidOperationException("Database connection is missing.");
    }
    public (UserItem User, string PasswordHash)? GetUser(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return null;
        }
        const string query = @"SELECT user_id, full_name, email, password_hash, role, phone, status
                            FROM [USER]
                            WHERE email = @Email";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Email", SqlDbType.VarChar, 120).Value = email.Trim();
        connection.Open();
        using var reader = command.ExecuteReader();
        if (!reader.Read())
        {
            return null;
        }

        var user = new UserItem
        {
            UserId = Convert.ToInt32(reader["user_id"]),
            FullName = Convert.ToString(reader["full_name"]) ?? "",
            Email = Convert.ToString(reader["email"]) ?? "",
            Role = Convert.ToString(reader["role"]) ?? "",
            Phone = Convert.ToString(reader["phone"]) ?? "",
            Status = Convert.ToString(reader["status"]) ?? ""
        };

        string passwordHash = Convert.ToString(reader["password_hash"]) ?? "";

        return (user, passwordHash);
    }

    public bool UpdatePasswordHash(int userId, string passwordHash)
    {
        const string query = @"UPDATE [USER]
                            SET password_hash = @PasswordHash
                            WHERE user_id = @UserId";

        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);

        command.Parameters.Add("@PasswordHash", SqlDbType.VarChar, 255).Value = passwordHash;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        connection.Open();

        return command.ExecuteNonQuery() == 1;
    }
}