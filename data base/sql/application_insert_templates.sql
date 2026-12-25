SELECT MAX(user_id) + 1 AS NextUserId
FROM [USER];
INSERT INTO [USER] (user_id, full_name, email, password_hash, role, phone, status)
VALUES (@UserId, @FullName, @Email, @PasswordHash, @Role, @Phone, @Status);
SELECT MAX(technician_id) + 1 AS NextTechnicianId
FROM TECHNICIAN;
INSERT INTO TECHNICIAN (technician_id, full_name, phone, specialization, status)
VALUES (@TechnicianId, @FullName, @Phone, @Specialization, @Status);
SELECT MAX(ticket_id) + 1 AS NextTicketId
FROM MAINTENANCE_TICKET;
INSERT INTO MAINTENANCE_TICKET
    (ticket_id, unit_id, submitted_by_user_id, technician_id, title, description, priority, status, created_at)
VALUES
    (@TicketId, @UnitId, @TenantUserId, NULL, @Title, @Description, @Priority, 'Open', @CreatedAt);

