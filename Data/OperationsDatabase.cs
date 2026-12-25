using System.Data;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class OperationsDatabase
{
    private readonly string _connectionString;

    public OperationsDatabase(IConfiguration configuration)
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

    private int NextId(SqlConnection connection, SqlTransaction transaction,
        string table, string column)
    {
        using var command = new SqlCommand(
            $"SELECT ISNULL(MAX({column}),0)+1 FROM {table} WITH (UPDLOCK,HOLDLOCK)",
            connection, transaction);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    private void AddUpdate(SqlConnection connection, SqlTransaction transaction,
        int ticketId, int userId, string status, string note)
    {
        int id = NextId(connection, transaction, "MAINTENANCE_UPDATE", "update_id");

        using var command = new SqlCommand("""
            INSERT INTO MAINTENANCE_UPDATE
            (update_id,ticket_id,updated_by_user_id,status,update_note,updated_at)
            VALUES (@Id,@TicketId,@UserId,@Status,@Note,GETDATE());
            """, connection, transaction);

        command.Parameters.AddWithValue("@Id", id);
        command.Parameters.AddWithValue("@TicketId", ticketId);
        command.Parameters.AddWithValue("@UserId", userId);
        command.Parameters.AddWithValue("@Status", status);
        command.Parameters.AddWithValue("@Note", note);

        command.ExecuteNonQuery();
    }

    public void CreateTicket(int unitId, int tenantId, string title,
        string description, string priority, int adminId)
    {
        if (unitId <= 0 || tenantId <= 0 ||
            string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(description))
            throw new InvalidOperationException("Complete all ticket fields.");

        if (priority != "High" && priority != "Medium" && priority != "Low")
            throw new InvalidOperationException("Invalid priority.");

        using var connection = Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        using (var check = new SqlCommand("""
            SELECT COUNT(*)
            FROM LEASE_CONTRACT LC
            JOIN [USER] U ON LC.tenant_user_id=U.user_id
            WHERE LC.unit_id=@UnitId AND LC.tenant_user_id=@TenantId
            AND LC.status='Active' AND U.role='Store Manager/Tenant'
            AND U.status='Active';
            """, connection, transaction))
        {
            check.Parameters.AddWithValue("@UnitId", unitId);
            check.Parameters.AddWithValue("@TenantId", tenantId);

            if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                throw new InvalidOperationException("Tenant does not have an active lease for this unit.");
        }

        int ticketId = NextId(connection, transaction, "MAINTENANCE_TICKET", "ticket_id");

        using (var command = new SqlCommand("""
            INSERT INTO MAINTENANCE_TICKET
            (ticket_id,unit_id,submitted_by_user_id,technician_id,
             title,description,priority,status,created_at)
            VALUES
            (@Id,@UnitId,@TenantId,NULL,@Title,@Description,
             @Priority,'Open',GETDATE());
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("@Id", ticketId);
            command.Parameters.AddWithValue("@UnitId", unitId);
            command.Parameters.AddWithValue("@TenantId", tenantId);
            command.Parameters.AddWithValue("@Title", title.Trim());
            command.Parameters.AddWithValue("@Description", description.Trim());
            command.Parameters.AddWithValue("@Priority", priority);

            command.ExecuteNonQuery();
        }

        AddUpdate(connection, transaction, ticketId, adminId, "Open", "Ticket created.");
        transaction.Commit();
    }

    public void AssignTechnician(int ticketId, int technicianId, int adminId, string note)
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        string status;

        using (var command = new SqlCommand("""
            SELECT status FROM MAINTENANCE_TICKET WITH (UPDLOCK,HOLDLOCK)
            WHERE ticket_id=@Id;
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("@Id", ticketId);
            var result = command.ExecuteScalar();

            if (result == null)
                throw new InvalidOperationException("Ticket not found.");

            status = Convert.ToString(result) ?? "";
        }

        if (status == "Resolved")
            throw new InvalidOperationException("Resolved tickets cannot be assigned.");

        using (var check = new SqlCommand("""
            SELECT COUNT(*) FROM TECHNICIAN
            WHERE technician_id=@Id AND status='Active';
            """, connection, transaction))
        {
            check.Parameters.AddWithValue("@Id", technicianId);

            if (Convert.ToInt32(check.ExecuteScalar()) == 0)
                throw new InvalidOperationException("Technician is not active.");
        }

        string newStatus = status == "Open" ? "Assigned" : status;

        using (var command = new SqlCommand("""
            UPDATE MAINTENANCE_TICKET
            SET technician_id=@TechnicianId,status=@Status
            WHERE ticket_id=@TicketId;
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("@TechnicianId", technicianId);
            command.Parameters.AddWithValue("@Status", newStatus);
            command.Parameters.AddWithValue("@TicketId", ticketId);
            command.ExecuteNonQuery();
        }

        AddUpdate(connection, transaction, ticketId, adminId, newStatus,
            string.IsNullOrWhiteSpace(note) ? "Technician assigned." : note.Trim());

        transaction.Commit();
    }

    public void UpdateTicketStatus(int ticketId, string status, string note, int adminId)
    {
        if (status != "Open" && status != "Assigned" &&
            status != "In Progress" && status != "Resolved")
            throw new InvalidOperationException("Invalid ticket status.");

        using var connection = Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        object? technicianId;

        using (var check = new SqlCommand("""
            SELECT technician_id FROM MAINTENANCE_TICKET WITH (UPDLOCK,HOLDLOCK)
            WHERE ticket_id=@Id;
            """, connection, transaction))
        {
            check.Parameters.AddWithValue("@Id", ticketId);
            technicianId = check.ExecuteScalar();

            if (technicianId == null)
                throw new InvalidOperationException("Ticket not found.");
        }

        if ((status == "Assigned" || status == "In Progress") &&
            technicianId == DBNull.Value)
            throw new InvalidOperationException("Assign a technician first.");

        using (var command = new SqlCommand("""
            UPDATE MAINTENANCE_TICKET SET status=@Status
            WHERE ticket_id=@Id;
            """, connection, transaction))
        {
            command.Parameters.AddWithValue("@Status", status);
            command.Parameters.AddWithValue("@Id", ticketId);
            command.ExecuteNonQuery();
        }

        AddUpdate(connection, transaction, ticketId, adminId, status,
            string.IsNullOrWhiteSpace(note) ? "Status changed to " + status : note.Trim());

        transaction.Commit();
    }
}
