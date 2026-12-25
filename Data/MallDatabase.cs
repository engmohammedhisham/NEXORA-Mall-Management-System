using System.Data;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public class MallDatabase
{
    private readonly string _connectionString;

    public MallDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB") ?? "";
    }

    private List<T> Read<T>(string query, Func<SqlDataReader, T> createItem, params SqlParameter[] parameters)
    {
        var items = new List<T>();
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(query, connection);
        command.Parameters.AddRange(parameters);
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
            items.Add(createItem(reader));
        return items;
    }
    private static string Text(SqlDataReader reader, string column) => reader[column] == DBNull.Value ? "" : Convert.ToString(reader[column]) ?? "";
    private static int Number(SqlDataReader reader, string column) => reader[column] == DBNull.Value ? 0 : Convert.ToInt32(reader[column]);
    private static decimal Amount(SqlDataReader reader, string column) => reader[column] == DBNull.Value ? 0 : Convert.ToDecimal(reader[column]);
    private static string Date(SqlDataReader reader, string column) => reader[column] == DBNull.Value ? "" : Convert.ToDateTime(reader[column]).ToString("yyyy-MM-dd");
    public DashboardCounts GetDashboardCounts()
    {
        const string query = """
            SELECT
                (SELECT COUNT(*) FROM COMMERCIAL_UNIT) AS UnitCount,
                (SELECT COUNT(*) FROM MALL_FLOOR) AS FloorCount,
                (SELECT COUNT(*) FROM LEASE_CONTRACT) AS LeaseCount,
                (SELECT COUNT(*) FROM RENT_INVOICE) AS InvoiceCount,
                (SELECT COUNT(*) FROM MAINTENANCE_TICKET) AS TicketCount,
                (SELECT COUNT(*) FROM [USER]) AS UserCount,
                (SELECT COUNT(*) FROM TECHNICIAN) AS TechnicianCount,
                (SELECT COUNT(*) FROM PAYMENT) AS PaymentCount,
                (SELECT COUNT(*) FROM UTILITY_READING) AS UtilityReadingCount,
                (SELECT COUNT(*) FROM STORE_PRODUCT) AS ProductCount,
                (SELECT COUNT(*) FROM SALES_TRANSACTION) AS SaleCount,
                (SELECT COUNT(*) FROM PROMOTION) AS PromotionCount,
                (SELECT COUNT(*) FROM MAINTENANCE_UPDATE) AS MaintenanceUpdateCount,
                (SELECT COUNT(*) FROM SALES_TRANSACTION_DETAIL) AS SaleDetailCount,
                (SELECT COUNT(*) FROM [USER]) +
                (SELECT COUNT(*) FROM MALL_FLOOR) +
                (SELECT COUNT(*) FROM TECHNICIAN) +
                (SELECT COUNT(*) FROM COMMERCIAL_UNIT) +
                (SELECT COUNT(*) FROM LEASE_CONTRACT) +
                (SELECT COUNT(*) FROM RENT_INVOICE) +
                (SELECT COUNT(*) FROM PAYMENT) +
                (SELECT COUNT(*) FROM UTILITY_READING) +
                (SELECT COUNT(*) FROM MAINTENANCE_TICKET) +
                (SELECT COUNT(*) FROM MAINTENANCE_UPDATE) +
                (SELECT COUNT(*) FROM STORE_PRODUCT) +
                (SELECT COUNT(*) FROM SALES_TRANSACTION) +
                (SELECT COUNT(*) FROM SALES_TRANSACTION_DETAIL) +
                (SELECT COUNT(*) FROM PROMOTION) AS TotalSampleRows,
                (SELECT COUNT(DISTINCT specialization) FROM TECHNICIAN) AS SpecializationCount;
            """;

        return Read(query, reader => new DashboardCounts
        {
            CommercialUnitCount = Number(reader, "UnitCount"),
            FloorCount = Number(reader, "FloorCount"),
            LeaseContractCount = Number(reader, "LeaseCount"),
            RentInvoiceCount = Number(reader, "InvoiceCount"),
            MaintenanceTicketCount = Number(reader, "TicketCount"),
            UserCount = Number(reader, "UserCount"),
            TechnicianCount = Number(reader, "TechnicianCount"),
            PaymentCount = Number(reader, "PaymentCount"),
            UtilityReadingCount = Number(reader, "UtilityReadingCount"),
            ProductCount = Number(reader, "ProductCount"),
            SaleCount = Number(reader, "SaleCount"),
            PromotionCount = Number(reader, "PromotionCount"),
            MaintenanceUpdateCount = Number(reader, "MaintenanceUpdateCount"),
            SaleDetailCount = Number(reader, "SaleDetailCount"),
            TotalSampleRows = Number(reader, "TotalSampleRows"),
            SpecializationCount = Number(reader, "SpecializationCount")
        }).FirstOrDefault() ?? new DashboardCounts();
    }

    public List<FloorItem> GetFloors()
    {
        const string query = "SELECT floor_id, floor_name, floor_number, zone FROM MALL_FLOOR ORDER BY floor_number";
        return Read(query, reader => new FloorItem
        {
            FloorId = Number(reader, "floor_id"),
            FloorName = Text(reader, "floor_name"),
            FloorNumber = Number(reader, "floor_number"),
            Zone = Text(reader, "zone")
        });
    }

    public List<UnitItem> GetUnits()
    {
        const string query = """
            SELECT COMMERCIAL_UNIT.unit_id, COMMERCIAL_UNIT.unit_number,
                   COMMERCIAL_UNIT.unit_type, COMMERCIAL_UNIT.area_sqm,
                   COMMERCIAL_UNIT.base_rent, COMMERCIAL_UNIT.status,
                   MALL_FLOOR.floor_name
            FROM COMMERCIAL_UNIT
            JOIN MALL_FLOOR ON COMMERCIAL_UNIT.floor_id = MALL_FLOOR.floor_id
            ORDER BY COMMERCIAL_UNIT.unit_id;
            """;

        return Read(query, reader => new UnitItem
        {
            UnitId = Number(reader, "unit_id"),
            UnitNumber = Text(reader, "unit_number"),
            UnitType = Text(reader, "unit_type"),
            AreaSqm = Amount(reader, "area_sqm"),
            BaseRent = Amount(reader, "base_rent"),
            Status = Text(reader, "status"),
            FloorName = Text(reader, "floor_name")
        });
    }

    public UnitItem GetUnitById(int unitId)
    {
        const string query = """
            SELECT COMMERCIAL_UNIT.unit_id, COMMERCIAL_UNIT.unit_number,
                   COMMERCIAL_UNIT.unit_type, COMMERCIAL_UNIT.area_sqm,
                   COMMERCIAL_UNIT.base_rent, COMMERCIAL_UNIT.status,
                   MALL_FLOOR.floor_name
            FROM COMMERCIAL_UNIT
            JOIN MALL_FLOOR ON COMMERCIAL_UNIT.floor_id = MALL_FLOOR.floor_id
            WHERE COMMERCIAL_UNIT.unit_id = @UnitId;
            """;

        return Read(query, reader => new UnitItem
        {
            UnitId = Number(reader, "unit_id"),
            UnitNumber = Text(reader, "unit_number"),
            UnitType = Text(reader, "unit_type"),
            AreaSqm = Amount(reader, "area_sqm"),
            BaseRent = Amount(reader, "base_rent"),
            Status = Text(reader, "status"),
            FloorName = Text(reader, "floor_name")
        }, new SqlParameter("@UnitId", unitId)).FirstOrDefault() ?? new UnitItem();
    }

    public List<UserItem> GetUsers()
    {
        const string query = "SELECT user_id, full_name, email, role, phone, status FROM [USER] ORDER BY user_id";
        return Read(query, reader => new UserItem
        {
            UserId = Number(reader, "user_id"),
            FullName = Text(reader, "full_name"),
            Email = Text(reader, "email"),
            Role = Text(reader, "role"),
            Phone = Text(reader, "phone"),
            Status = Text(reader, "status")
        });
    }

    public List<TechnicianItem> GetTechnicians()
    {
        const string query = "SELECT technician_id, full_name, phone, specialization, status FROM TECHNICIAN ORDER BY technician_id";
        return Read(query, reader => new TechnicianItem
        {
            TechnicianId = Number(reader, "technician_id"),
            FullName = Text(reader, "full_name"),
            Phone = Text(reader, "phone"),
            Specialization = Text(reader, "specialization"),
            Status = Text(reader, "status")
        });
    }

    public List<LeaseItem> GetLeases()
    {
        const string query = """
            SELECT LEASE_CONTRACT.lease_id, LEASE_CONTRACT.unit_id,
                   [USER].full_name, COMMERCIAL_UNIT.unit_number,
                   LEASE_CONTRACT.start_date, LEASE_CONTRACT.end_date,
                   LEASE_CONTRACT.monthly_rent, LEASE_CONTRACT.deposit_amount,
                   LEASE_CONTRACT.status
            FROM LEASE_CONTRACT
            JOIN [USER] ON LEASE_CONTRACT.tenant_user_id = [USER].user_id
            JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
            ORDER BY LEASE_CONTRACT.lease_id;
            """;

        return Read(query, reader => new LeaseItem
        {
            LeaseId = Number(reader, "lease_id"),
            UnitId = Number(reader, "unit_id"),
            TenantName = Text(reader, "full_name"),
            UnitNumber = Text(reader, "unit_number"),
            StartDate = Date(reader, "start_date"),
            EndDate = Date(reader, "end_date"),
            MonthlyRent = Amount(reader, "monthly_rent"),
            DepositAmount = Amount(reader, "deposit_amount"),
            Status = Text(reader, "status")
        });
    }

    public LeaseItem GetTenantLease(int tenantUserId)
    {
        const string query = """
            SELECT LEASE_CONTRACT.lease_id, LEASE_CONTRACT.unit_id,
                   [USER].full_name, COMMERCIAL_UNIT.unit_number,
                   LEASE_CONTRACT.start_date, LEASE_CONTRACT.end_date,
                   LEASE_CONTRACT.monthly_rent, LEASE_CONTRACT.deposit_amount,
                   LEASE_CONTRACT.status
            FROM LEASE_CONTRACT
            JOIN [USER] ON LEASE_CONTRACT.tenant_user_id = [USER].user_id
            JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
            WHERE LEASE_CONTRACT.lease_id =
                (SELECT MIN(lease_id) FROM LEASE_CONTRACT WHERE tenant_user_id = @TenantUserId);
            """;

        return Read(query, reader => new LeaseItem
        {
            LeaseId = Number(reader, "lease_id"),
            UnitId = Number(reader, "unit_id"),
            TenantName = Text(reader, "full_name"),
            UnitNumber = Text(reader, "unit_number"),
            StartDate = Date(reader, "start_date"),
            EndDate = Date(reader, "end_date"),
            MonthlyRent = Amount(reader, "monthly_rent"),
            DepositAmount = Amount(reader, "deposit_amount"),
            Status = Text(reader, "status")
        }, new SqlParameter("@TenantUserId", tenantUserId)).FirstOrDefault() ?? new LeaseItem();
    }

    public List<InvoiceItem> GetInvoices()
    {
        const string query = """
            SELECT RENT_INVOICE.invoice_id, [USER].full_name,
                   COMMERCIAL_UNIT.unit_number, RENT_INVOICE.billing_month,
                   RENT_INVOICE.rent_amount, RENT_INVOICE.utility_amount,
                   RENT_INVOICE.total_amount, RENT_INVOICE.due_date,
                   RENT_INVOICE.status
            FROM RENT_INVOICE
            JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
            JOIN [USER] ON LEASE_CONTRACT.tenant_user_id = [USER].user_id
            JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
            ORDER BY RENT_INVOICE.invoice_id;
            """;

        return Read(query, reader => new InvoiceItem
        {
            InvoiceId = Number(reader, "invoice_id"),
            TenantName = Text(reader, "full_name"),
            UnitNumber = Text(reader, "unit_number"),
            BillingMonth = Date(reader, "billing_month"),
            RentAmount = Amount(reader, "rent_amount"),
            UtilityAmount = Amount(reader, "utility_amount"),
            TotalAmount = Amount(reader, "total_amount"),
            DueDate = Date(reader, "due_date"),
            Status = Text(reader, "status")
        });
    }

    public List<InvoiceItem> GetTenantInvoices(int tenantUserId)
    {
        const string query = """
            SELECT RENT_INVOICE.invoice_id, [USER].full_name,
                   COMMERCIAL_UNIT.unit_number, RENT_INVOICE.billing_month,
                   RENT_INVOICE.rent_amount, RENT_INVOICE.utility_amount,
                   RENT_INVOICE.total_amount, RENT_INVOICE.due_date,
                   RENT_INVOICE.status
            FROM RENT_INVOICE
            JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
            JOIN [USER] ON LEASE_CONTRACT.tenant_user_id = [USER].user_id
            JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
            WHERE LEASE_CONTRACT.tenant_user_id = @TenantUserId
            ORDER BY RENT_INVOICE.billing_month DESC;
            """;

        return Read(query, reader => new InvoiceItem
        {
            InvoiceId = Number(reader, "invoice_id"),
            TenantName = Text(reader, "full_name"),
            UnitNumber = Text(reader, "unit_number"),
            BillingMonth = Date(reader, "billing_month"),
            RentAmount = Amount(reader, "rent_amount"),
            UtilityAmount = Amount(reader, "utility_amount"),
            TotalAmount = Amount(reader, "total_amount"),
            DueDate = Date(reader, "due_date"),
            Status = Text(reader, "status")
        }, new SqlParameter("@TenantUserId", tenantUserId));
    }

    public List<PaymentItem> GetPayments()
    {
        const string query = "SELECT payment_id, invoice_id, payment_date, amount, payment_method, payment_status FROM PAYMENT ORDER BY payment_id";
        return Read(query, reader => new PaymentItem
        {
            PaymentId = Number(reader, "payment_id"),
            InvoiceId = Number(reader, "invoice_id"),
            PaymentDate = Date(reader, "payment_date"),
            Amount = Amount(reader, "amount"),
            PaymentMethod = Text(reader, "payment_method"),
            PaymentStatus = Text(reader, "payment_status")
        });
    }

    public List<PaymentItem> GetTenantPayments(int tenantUserId)
    {
        const string query = """
            SELECT PAYMENT.payment_id, PAYMENT.invoice_id, PAYMENT.payment_date,
                   PAYMENT.amount, PAYMENT.payment_method, PAYMENT.payment_status
            FROM PAYMENT
            JOIN RENT_INVOICE ON PAYMENT.invoice_id = RENT_INVOICE.invoice_id
            JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
            WHERE LEASE_CONTRACT.tenant_user_id = @TenantUserId
            ORDER BY PAYMENT.payment_id;
            """;

        return Read(query, reader => new PaymentItem
        {
            PaymentId = Number(reader, "payment_id"),
            InvoiceId = Number(reader, "invoice_id"),
            PaymentDate = Date(reader, "payment_date"),
            Amount = Amount(reader, "amount"),
            PaymentMethod = Text(reader, "payment_method"),
            PaymentStatus = Text(reader, "payment_status")
        }, new SqlParameter("@TenantUserId", tenantUserId));
    }

    public List<UtilityReadingItem> GetUtilityReadings()
    {
        const string query = """
            SELECT UTILITY_READING.reading_id, UTILITY_READING.invoice_id,
                   COMMERCIAL_UNIT.unit_number, UTILITY_READING.utility_type,
                   UTILITY_READING.previous_reading, UTILITY_READING.current_reading,
                   UTILITY_READING.consumption, UTILITY_READING.reading_date
            FROM UTILITY_READING
            JOIN RENT_INVOICE ON UTILITY_READING.invoice_id = RENT_INVOICE.invoice_id
            JOIN LEASE_CONTRACT ON RENT_INVOICE.lease_id = LEASE_CONTRACT.lease_id
            JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
            ORDER BY UTILITY_READING.reading_id;
            """;

        return Read(query, reader => new UtilityReadingItem
        {
            ReadingId = Number(reader, "reading_id"),
            InvoiceId = Number(reader, "invoice_id"),
            UnitNumber = Text(reader, "unit_number"),
            UtilityType = Text(reader, "utility_type"),
            PreviousReading = Amount(reader, "previous_reading"),
            CurrentReading = Amount(reader, "current_reading"),
            Consumption = Amount(reader, "consumption"),
            ReadingDate = Date(reader, "reading_date")
        });
    }

    public List<TicketItem> GetTickets()
    {
        const string query = """
            SELECT MAINTENANCE_TICKET.ticket_id, COMMERCIAL_UNIT.unit_number,
                   [USER].full_name AS submitted_by, TECHNICIAN.full_name AS technician_name,
                   MAINTENANCE_TICKET.title, MAINTENANCE_TICKET.priority,
                   MAINTENANCE_TICKET.status, MAINTENANCE_TICKET.created_at
            FROM MAINTENANCE_TICKET
            JOIN COMMERCIAL_UNIT ON MAINTENANCE_TICKET.unit_id = COMMERCIAL_UNIT.unit_id
            JOIN [USER] ON MAINTENANCE_TICKET.submitted_by_user_id = [USER].user_id
            LEFT JOIN TECHNICIAN ON MAINTENANCE_TICKET.technician_id = TECHNICIAN.technician_id
            ORDER BY MAINTENANCE_TICKET.ticket_id;
            """;

        return Read(query, reader => new TicketItem
        {
            TicketId = Number(reader, "ticket_id"),
            UnitNumber = Text(reader, "unit_number"),
            SubmittedBy = Text(reader, "submitted_by"),
            TechnicianName = Text(reader, "technician_name"),
            Title = Text(reader, "title"),
            Priority = Text(reader, "priority"),
            Status = Text(reader, "status"),
            CreatedAt = Text(reader, "created_at")
        });
    }

    public List<TicketItem> GetTenantTickets(int tenantUserId)
    {
        const string query = """
            SELECT MAINTENANCE_TICKET.ticket_id, COMMERCIAL_UNIT.unit_number,
                   [USER].full_name AS submitted_by, TECHNICIAN.full_name AS technician_name,
                   MAINTENANCE_TICKET.title, MAINTENANCE_TICKET.priority,
                   MAINTENANCE_TICKET.status, MAINTENANCE_TICKET.created_at
            FROM MAINTENANCE_TICKET
            JOIN COMMERCIAL_UNIT ON MAINTENANCE_TICKET.unit_id = COMMERCIAL_UNIT.unit_id
            JOIN [USER] ON MAINTENANCE_TICKET.submitted_by_user_id = [USER].user_id
            LEFT JOIN TECHNICIAN ON MAINTENANCE_TICKET.technician_id = TECHNICIAN.technician_id
            WHERE MAINTENANCE_TICKET.submitted_by_user_id = @TenantUserId
            ORDER BY MAINTENANCE_TICKET.ticket_id DESC;
            """;

        return Read(query, reader => new TicketItem
        {
            TicketId = Number(reader, "ticket_id"),
            UnitNumber = Text(reader, "unit_number"),
            SubmittedBy = Text(reader, "submitted_by"),
            TechnicianName = Text(reader, "technician_name"),
            Title = Text(reader, "title"),
            Priority = Text(reader, "priority"),
            Status = Text(reader, "status"),
            CreatedAt = Text(reader, "created_at")
        }, new SqlParameter("@TenantUserId", tenantUserId));
    }

    public List<ProductItem> GetProducts()
    {
        const string query = """
            SELECT STORE_PRODUCT.product_id, COMMERCIAL_UNIT.unit_number,
                   COMMERCIAL_UNIT.unit_type AS store_name,
                   STORE_PRODUCT.product_name, STORE_PRODUCT.sku,
                   STORE_PRODUCT.category, STORE_PRODUCT.unit_price,
                   STORE_PRODUCT.stock_quantity, STORE_PRODUCT.reorder_level
            FROM STORE_PRODUCT
            JOIN COMMERCIAL_UNIT ON STORE_PRODUCT.unit_id = COMMERCIAL_UNIT.unit_id
            ORDER BY COMMERCIAL_UNIT.unit_number, STORE_PRODUCT.product_id;
            """;

        return Read(query, reader => new ProductItem
        {
            ProductId = Number(reader, "product_id"),
            UnitNumber = Text(reader, "unit_number"),
            StoreName = Text(reader, "store_name"),
            ProductName = Text(reader, "product_name"),
            Sku = Text(reader, "sku"),
            Category = Text(reader, "category"),
            UnitPrice = Amount(reader, "unit_price"),
            StockQuantity = Number(reader, "stock_quantity"),
            ReorderLevel = Number(reader, "reorder_level")
        });
    }

    public List<UnitItem> GetTenantStoreUnits(int tenantUserId)
    {
        const string query = """
            SELECT DISTINCT COMMERCIAL_UNIT.unit_id, COMMERCIAL_UNIT.unit_number,
                   COMMERCIAL_UNIT.unit_type, COMMERCIAL_UNIT.area_sqm,
                   COMMERCIAL_UNIT.base_rent, COMMERCIAL_UNIT.status,
                   MALL_FLOOR.floor_name
            FROM LEASE_CONTRACT
            JOIN COMMERCIAL_UNIT ON LEASE_CONTRACT.unit_id = COMMERCIAL_UNIT.unit_id
            LEFT JOIN MALL_FLOOR ON COMMERCIAL_UNIT.floor_id = MALL_FLOOR.floor_id
            WHERE LEASE_CONTRACT.tenant_user_id = @TenantUserId
              AND UPPER(LTRIM(RTRIM(LEASE_CONTRACT.status))) = 'ACTIVE'
              AND CAST(LEASE_CONTRACT.start_date AS date) <= CAST(GETDATE() AS date)
              AND (LEASE_CONTRACT.end_date IS NULL
                   OR CAST(LEASE_CONTRACT.end_date AS date) >= CAST(GETDATE() AS date))
            ORDER BY COMMERCIAL_UNIT.unit_number;
            """;

        return Read(query, reader => new UnitItem
        {
            UnitId = Number(reader, "unit_id"),
            UnitNumber = Text(reader, "unit_number"),
            UnitType = Text(reader, "unit_type"),
            AreaSqm = Amount(reader, "area_sqm"),
            BaseRent = Amount(reader, "base_rent"),
            Status = Text(reader, "status"),
            FloorName = Text(reader, "floor_name")
        }, new SqlParameter("@TenantUserId", tenantUserId));
    }

    public List<ProductItem> GetTenantProducts(int tenantUserId)
    {
        const string query = """
            SELECT STORE_PRODUCT.product_id, COMMERCIAL_UNIT.unit_number,
                   STORE_PRODUCT.product_name, STORE_PRODUCT.sku,
                   STORE_PRODUCT.category, STORE_PRODUCT.unit_price,
                   STORE_PRODUCT.stock_quantity, STORE_PRODUCT.reorder_level
            FROM STORE_PRODUCT
            JOIN COMMERCIAL_UNIT ON STORE_PRODUCT.unit_id = COMMERCIAL_UNIT.unit_id
            WHERE EXISTS
            (
                SELECT 1
                FROM LEASE_CONTRACT
                WHERE LEASE_CONTRACT.unit_id = STORE_PRODUCT.unit_id
                  AND LEASE_CONTRACT.tenant_user_id = @TenantUserId
                  AND UPPER(LTRIM(RTRIM(LEASE_CONTRACT.status))) = 'ACTIVE'
                  AND CAST(LEASE_CONTRACT.start_date AS date) <= CAST(GETDATE() AS date)
                  AND (LEASE_CONTRACT.end_date IS NULL
                       OR CAST(LEASE_CONTRACT.end_date AS date) >= CAST(GETDATE() AS date))
            )
            ORDER BY COMMERCIAL_UNIT.unit_number, STORE_PRODUCT.product_id;
            """;

        return Read(query, reader => new ProductItem
        {
            ProductId = Number(reader, "product_id"),
            UnitNumber = Text(reader, "unit_number"),
            ProductName = Text(reader, "product_name"),
            Sku = Text(reader, "sku"),
            Category = Text(reader, "category"),
            UnitPrice = Amount(reader, "unit_price"),
            StockQuantity = Number(reader, "stock_quantity"),
            ReorderLevel = Number(reader, "reorder_level")
        }, new SqlParameter("@TenantUserId", tenantUserId));
    }

    public void AddTenantProduct(
        int tenantUserId, int unitId, string productName,
        string sku, string category, decimal unitPrice)
    {
        if (tenantUserId <= 0 || unitId <= 0 ||
            string.IsNullOrWhiteSpace(productName) ||
            string.IsNullOrWhiteSpace(sku) ||
            string.IsNullOrWhiteSpace(category) ||
            productName.Trim().Length > 120 ||
            sku.Trim().Length > 60 ||
            category.Trim().Length > 60 || unitPrice <= 0)
            throw new InvalidOperationException("Enter valid product details and a price greater than zero.");

        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string leaseQuery = """
                SELECT COUNT(1)
                FROM LEASE_CONTRACT
                WHERE tenant_user_id = @TenantUserId
                  AND unit_id = @UnitId
                  AND UPPER(LTRIM(RTRIM(status))) = 'ACTIVE'
                  AND CAST(start_date AS date) <= CAST(GETDATE() AS date)
                  AND (end_date IS NULL OR CAST(end_date AS date) >= CAST(GETDATE() AS date));
                """;

            using (var leaseCommand = new SqlCommand(leaseQuery, connection, transaction))
            {
                leaseCommand.Parameters.AddWithValue("@TenantUserId", tenantUserId);
                leaseCommand.Parameters.AddWithValue("@UnitId", unitId);
                if (Convert.ToInt32(leaseCommand.ExecuteScalar()) == 0)
                    throw new InvalidOperationException("You can only add products to a store covered by your active lease.");
            }

            const string skuQuery = """
                SELECT COUNT(1)
                FROM STORE_PRODUCT
                WHERE UPPER(LTRIM(RTRIM(sku))) = UPPER(LTRIM(RTRIM(@Sku)));
                """;

            using (var skuCommand = new SqlCommand(skuQuery, connection, transaction))
            {
                skuCommand.Parameters.AddWithValue("@Sku", sku.Trim());
                if (Convert.ToInt32(skuCommand.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("This SKU is already used by another product.");
            }

            using var idCommand = new SqlCommand(
                "SELECT ISNULL(MAX(product_id), 0) + 1 FROM STORE_PRODUCT WITH (UPDLOCK, HOLDLOCK);",
                connection, transaction);

            var nextProductId = Convert.ToInt32(idCommand.ExecuteScalar());

            const string insertQuery = """
                INSERT INTO STORE_PRODUCT
                    (product_id, unit_id, product_name, sku, category, unit_price, stock_quantity, reorder_level)
                VALUES
                    (@ProductId, @UnitId, @ProductName, @Sku, @Category, @UnitPrice, 0, 0);
                """;

            using (var insertCommand = new SqlCommand(insertQuery, connection, transaction))
            {
                insertCommand.Parameters.AddWithValue("@ProductId", nextProductId);
                insertCommand.Parameters.AddWithValue("@UnitId", unitId);
                insertCommand.Parameters.AddWithValue("@ProductName", productName.Trim());
                insertCommand.Parameters.AddWithValue("@Sku", sku.Trim());
                insertCommand.Parameters.AddWithValue("@Category", category.Trim());
                insertCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = unitPrice;
                insertCommand.Parameters["@UnitPrice"].Precision = 18;
                insertCommand.Parameters["@UnitPrice"].Scale = 2;
                insertCommand.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void UpdateTenantProduct(
        int tenantUserId, int productId, string productName,
        string sku, string category, decimal unitPrice)
    {
        if (tenantUserId <= 0 || productId <= 0 ||
            string.IsNullOrWhiteSpace(productName) ||
            string.IsNullOrWhiteSpace(sku) ||
            string.IsNullOrWhiteSpace(category) ||
            productName.Trim().Length > 120 ||
            sku.Trim().Length > 60 ||
            category.Trim().Length > 60 || unitPrice <= 0)
            throw new InvalidOperationException("Enter valid product details and a price greater than zero.");

        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string ownershipQuery = """
                SELECT COUNT(1)
                FROM STORE_PRODUCT
                WHERE product_id = @ProductId
                  AND EXISTS
                  (
                      SELECT 1
                      FROM LEASE_CONTRACT
                      WHERE LEASE_CONTRACT.unit_id = STORE_PRODUCT.unit_id
                        AND LEASE_CONTRACT.tenant_user_id = @TenantUserId
                        AND UPPER(LTRIM(RTRIM(LEASE_CONTRACT.status))) = 'ACTIVE'
                        AND CAST(LEASE_CONTRACT.start_date AS date) <= CAST(GETDATE() AS date)
                        AND (LEASE_CONTRACT.end_date IS NULL
                             OR CAST(LEASE_CONTRACT.end_date AS date) >= CAST(GETDATE() AS date))
                  );
                """;

            using (var ownershipCommand = new SqlCommand(ownershipQuery, connection, transaction))
            {
                ownershipCommand.Parameters.AddWithValue("@ProductId", productId);
                ownershipCommand.Parameters.AddWithValue("@TenantUserId", tenantUserId);
                if (Convert.ToInt32(ownershipCommand.ExecuteScalar()) == 0)
                    throw new InvalidOperationException("You can only edit products belonging to one of your currently leased stores.");
            }

            const string skuQuery = """
                SELECT COUNT(1)
                FROM STORE_PRODUCT
                WHERE product_id <> @ProductId
                  AND UPPER(LTRIM(RTRIM(sku))) = UPPER(LTRIM(RTRIM(@Sku)));
                """;

            using (var skuCommand = new SqlCommand(skuQuery, connection, transaction))
            {
                skuCommand.Parameters.AddWithValue("@ProductId", productId);
                skuCommand.Parameters.AddWithValue("@Sku", sku.Trim());
                if (Convert.ToInt32(skuCommand.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("This SKU is already used by another product.");
            }

            const string updateQuery = """
                UPDATE STORE_PRODUCT
                SET product_name = @ProductName,
                    sku = @Sku,
                    category = @Category,
                    unit_price = @UnitPrice
                WHERE product_id = @ProductId
                  AND EXISTS
                  (
                      SELECT 1
                      FROM LEASE_CONTRACT
                      WHERE LEASE_CONTRACT.unit_id = STORE_PRODUCT.unit_id
                        AND LEASE_CONTRACT.tenant_user_id = @TenantUserId
                        AND UPPER(LTRIM(RTRIM(LEASE_CONTRACT.status))) = 'ACTIVE'
                        AND CAST(LEASE_CONTRACT.start_date AS date) <= CAST(GETDATE() AS date)
                        AND (LEASE_CONTRACT.end_date IS NULL
                             OR CAST(LEASE_CONTRACT.end_date AS date) >= CAST(GETDATE() AS date))
                  );
                """;

            using (var updateCommand = new SqlCommand(updateQuery, connection, transaction))
            {
                updateCommand.Parameters.AddWithValue("@ProductId", productId);
                updateCommand.Parameters.AddWithValue("@TenantUserId", tenantUserId);
                updateCommand.Parameters.AddWithValue("@ProductName", productName.Trim());
                updateCommand.Parameters.AddWithValue("@Sku", sku.Trim());
                updateCommand.Parameters.AddWithValue("@Category", category.Trim());
                updateCommand.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = unitPrice;
                updateCommand.Parameters["@UnitPrice"].Precision = 18;
                updateCommand.Parameters["@UnitPrice"].Scale = 2;

                if (updateCommand.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("The product was not found in one of your currently leased stores.");
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void DeleteTenantProduct(int tenantUserId, int productId)
    {
        if (tenantUserId <= 0 || productId <= 0)
            throw new InvalidOperationException("The selected product is not valid.");

        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string ownershipQuery = """
                SELECT COUNT(1)
                FROM STORE_PRODUCT
                WHERE product_id = @ProductId
                  AND EXISTS
                  (
                      SELECT 1
                      FROM LEASE_CONTRACT
                      WHERE LEASE_CONTRACT.unit_id = STORE_PRODUCT.unit_id
                        AND LEASE_CONTRACT.tenant_user_id = @TenantUserId
                        AND UPPER(LTRIM(RTRIM(LEASE_CONTRACT.status))) = 'ACTIVE'
                        AND CAST(LEASE_CONTRACT.start_date AS date) <= CAST(GETDATE() AS date)
                        AND (LEASE_CONTRACT.end_date IS NULL
                             OR CAST(LEASE_CONTRACT.end_date AS date) >= CAST(GETDATE() AS date))
                  );
                """;

            using (var ownershipCommand = new SqlCommand(ownershipQuery, connection, transaction))
            {
                ownershipCommand.Parameters.AddWithValue("@ProductId", productId);
                ownershipCommand.Parameters.AddWithValue("@TenantUserId", tenantUserId);

                if (Convert.ToInt32(ownershipCommand.ExecuteScalar()) == 0)
                    throw new InvalidOperationException("You can only delete products belonging to one of your currently leased stores.");
            }

            const string salesQuery = "SELECT COUNT(1) FROM SALES_TRANSACTION_DETAIL WHERE product_id = @ProductId;";

            using (var salesCommand = new SqlCommand(salesQuery, connection, transaction))
            {
                salesCommand.Parameters.AddWithValue("@ProductId", productId);
                if (Convert.ToInt32(salesCommand.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("This product is linked to recorded sales and cannot be deleted.");
            }

            const string deleteQuery = "DELETE FROM STORE_PRODUCT WHERE product_id = @ProductId;";

            using (var deleteCommand = new SqlCommand(deleteQuery, connection, transaction))
            {
                deleteCommand.Parameters.AddWithValue("@ProductId", productId);
                if (deleteCommand.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("The product could not be deleted.");
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public List<SaleItem> GetSales()
    {
        const string query = """
            SELECT SALES_TRANSACTION.sale_id, COMMERCIAL_UNIT.unit_number,
                   [USER].full_name AS recorded_by, SALES_TRANSACTION.sale_date,
                   SALES_TRANSACTION.payment_method, SALES_TRANSACTION.total_amount
            FROM SALES_TRANSACTION
            JOIN COMMERCIAL_UNIT ON SALES_TRANSACTION.unit_id = COMMERCIAL_UNIT.unit_id
            JOIN [USER] ON SALES_TRANSACTION.recorded_by_user_id = [USER].user_id
            ORDER BY SALES_TRANSACTION.sale_id;
            """;

        return Read(query, reader => new SaleItem
        {
            SaleId = Number(reader, "sale_id"),
            UnitNumber = Text(reader, "unit_number"),
            RecordedBy = Text(reader, "recorded_by"),
            SaleDate = Date(reader, "sale_date"),
            PaymentMethod = Text(reader, "payment_method"),
            TotalAmount = Amount(reader, "total_amount")
        });
    }

    public List<SaleItem> GetTenantSales(int tenantUserId)
    {
        const string query = """
            SELECT SALES_TRANSACTION.sale_id, COMMERCIAL_UNIT.unit_number,
                   [USER].full_name AS recorded_by, SALES_TRANSACTION.sale_date,
                   SALES_TRANSACTION.payment_method, SALES_TRANSACTION.total_amount
            FROM SALES_TRANSACTION
            JOIN COMMERCIAL_UNIT ON SALES_TRANSACTION.unit_id = COMMERCIAL_UNIT.unit_id
            JOIN [USER] ON SALES_TRANSACTION.recorded_by_user_id = [USER].user_id
            WHERE SALES_TRANSACTION.unit_id =
                (SELECT unit_id FROM LEASE_CONTRACT
                 WHERE lease_id = (SELECT MIN(lease_id) FROM LEASE_CONTRACT WHERE tenant_user_id = @TenantUserId))
            ORDER BY SALES_TRANSACTION.sale_id;
            """;

        return Read(query, reader => new SaleItem
        {
            SaleId = Number(reader, "sale_id"),
            UnitNumber = Text(reader, "unit_number"),
            RecordedBy = Text(reader, "recorded_by"),
            SaleDate = Date(reader, "sale_date"),
            PaymentMethod = Text(reader, "payment_method"),
            TotalAmount = Amount(reader, "total_amount")
        }, new SqlParameter("@TenantUserId", tenantUserId));
    }

    public List<PromotionItem> GetPromotions()
    {
        const string query = """
            SELECT PROMOTION.promotion_id, COMMERCIAL_UNIT.unit_number,
                   [USER].full_name AS created_by, PROMOTION.title,
                   PROMOTION.discount_type, PROMOTION.discount_value,
                   PROMOTION.start_date, PROMOTION.end_date, PROMOTION.status
            FROM PROMOTION
            JOIN COMMERCIAL_UNIT ON PROMOTION.unit_id = COMMERCIAL_UNIT.unit_id
            JOIN [USER] ON PROMOTION.created_by_user_id = [USER].user_id
            ORDER BY PROMOTION.promotion_id;
            """;

        return Read(query, reader => new PromotionItem
        {
            PromotionId = Number(reader, "promotion_id"),
            UnitNumber = Text(reader, "unit_number"),
            CreatedBy = Text(reader, "created_by"),
            Title = Text(reader, "title"),
            DiscountType = Text(reader, "discount_type"),
            DiscountValue = Amount(reader, "discount_value"),
            StartDate = Date(reader, "start_date"),
            EndDate = Date(reader, "end_date"),
            Status = Text(reader, "status")
        });
    }

    public List<PromotionItem> GetTenantPromotions(int tenantUserId)
    {
        const string query = """
            SELECT PROMOTION.promotion_id, COMMERCIAL_UNIT.unit_number,
                   [USER].full_name AS created_by, PROMOTION.title,
                   PROMOTION.discount_type, PROMOTION.discount_value,
                   PROMOTION.start_date, PROMOTION.end_date, PROMOTION.status
            FROM PROMOTION
            JOIN COMMERCIAL_UNIT ON PROMOTION.unit_id = COMMERCIAL_UNIT.unit_id
            JOIN [USER] ON PROMOTION.created_by_user_id = [USER].user_id
            WHERE PROMOTION.unit_id =
                (SELECT unit_id FROM LEASE_CONTRACT
                 WHERE lease_id = (SELECT MIN(lease_id) FROM LEASE_CONTRACT WHERE tenant_user_id = @TenantUserId))
            ORDER BY PROMOTION.promotion_id;
            """;

        return Read(query, reader => new PromotionItem
        {
            PromotionId = Number(reader, "promotion_id"),
            UnitNumber = Text(reader, "unit_number"),
            CreatedBy = Text(reader, "created_by"),
            Title = Text(reader, "title"),
            DiscountType = Text(reader, "discount_type"),
            DiscountValue = Amount(reader, "discount_value"),
            StartDate = Date(reader, "start_date"),
            EndDate = Date(reader, "end_date"),
            Status = Text(reader, "status")
        }, new SqlParameter("@TenantUserId", tenantUserId));
    }

    public void AddUser(UserItem user, string passwordHash)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var idCommand = new SqlCommand("SELECT MAX(user_id) FROM [USER]", connection);
        var lastId = idCommand.ExecuteScalar();
        var nextId = lastId == DBNull.Value ? 1 : Convert.ToInt32(lastId) + 1;

        const string query = """
            INSERT INTO [USER] (user_id, full_name, email, password_hash, role, phone, status)
            VALUES (@UserId, @FullName, @Email, @PasswordHash, @Role, @Phone, @Status);
            """;

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@UserId", nextId);
        command.Parameters.AddWithValue("@FullName", user.FullName);
        command.Parameters.AddWithValue("@Email", user.Email);
        command.Parameters.AddWithValue("@PasswordHash", passwordHash);
        command.Parameters.AddWithValue("@Role", user.Role);
        command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = string.IsNullOrWhiteSpace(user.Phone) ? DBNull.Value : user.Phone;
        command.Parameters.AddWithValue("@Status", user.Status);
        command.ExecuteNonQuery();
    }

    public void AddTechnician(TechnicianItem technician)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();
        using var idCommand = new SqlCommand("SELECT MAX(technician_id) FROM TECHNICIAN", connection);
        var lastId = idCommand.ExecuteScalar();
        var nextId = lastId == DBNull.Value ? 1 : Convert.ToInt32(lastId) + 1;

        const string query = """
            INSERT INTO TECHNICIAN (technician_id, full_name, phone, specialization, status)
            VALUES (@TechnicianId, @FullName, @Phone, @Specialization, @Status);
            """;

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@TechnicianId", nextId);
        command.Parameters.AddWithValue("@FullName", technician.FullName);
        command.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value = string.IsNullOrWhiteSpace(technician.Phone) ? DBNull.Value : technician.Phone;
        command.Parameters.AddWithValue("@Specialization", technician.Specialization);
        command.Parameters.AddWithValue("@Status", technician.Status);
        command.ExecuteNonQuery();
    }

    public void AddMaintenanceTicket(int tenantUserId, string title, string description, string priority)
    {
        using var connection = new SqlConnection(_connectionString);
        connection.Open();

        const string unitQuery = """
            SELECT unit_id FROM LEASE_CONTRACT
            WHERE lease_id = (SELECT MIN(lease_id) FROM LEASE_CONTRACT WHERE tenant_user_id = @TenantUserId);
            """;

        using var unitCommand = new SqlCommand(unitQuery, connection);
        unitCommand.Parameters.AddWithValue("@TenantUserId", tenantUserId);
        var unitIdValue = unitCommand.ExecuteScalar();

        if (unitIdValue == null || unitIdValue == DBNull.Value)
            throw new InvalidOperationException("The selected tenant does not have a lease contract.");

        var unitId = Convert.ToInt32(unitIdValue);
        using var idCommand = new SqlCommand("SELECT MAX(ticket_id) FROM MAINTENANCE_TICKET", connection);
        var lastId = idCommand.ExecuteScalar();
        var nextId = lastId == DBNull.Value ? 1 : Convert.ToInt32(lastId) + 1;

        const string query = """
            INSERT INTO MAINTENANCE_TICKET
                (ticket_id, unit_id, submitted_by_user_id, technician_id, title, description, priority, status, created_at)
            VALUES (@TicketId, @UnitId, @TenantUserId, NULL, @Title, @Description, @Priority, 'Open', @CreatedAt);
            """;

        using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@TicketId", nextId);
        command.Parameters.AddWithValue("@UnitId", unitId);
        command.Parameters.AddWithValue("@TenantUserId", tenantUserId);
        command.Parameters.AddWithValue("@Title", title);
        command.Parameters.AddWithValue("@Description", description);
        command.Parameters.AddWithValue("@Priority", priority);
        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        command.ExecuteNonQuery();
    }

    public List<TicketItem> GetTenantMaintenanceRequests(int userId)
    {
        const string sql = """
            SELECT MT.ticket_id, MT.unit_id, CU.unit_number,
                   U.full_name AS submitted_by, MT.title, MT.description,
                   MT.priority, MT.status, T.full_name AS technician_name,
                   MT.created_at
            FROM MAINTENANCE_TICKET MT
            JOIN COMMERCIAL_UNIT CU ON MT.unit_id = CU.unit_id
            JOIN [USER] U ON MT.submitted_by_user_id = U.user_id
            LEFT JOIN TECHNICIAN T ON MT.technician_id = T.technician_id
            WHERE MT.submitted_by_user_id = @UserId
            ORDER BY MT.created_at DESC;
            """;

        return Read(sql, r => new TicketItem
        {
            TicketId = Number(r, "ticket_id"),
            UnitId = Number(r, "unit_id"),
            UnitNumber = Text(r, "unit_number"),
            SubmittedBy = Text(r, "submitted_by"),
            Title = Text(r, "title"),
            Description = Text(r, "description"),
            Priority = Text(r, "priority"),
            Status = Text(r, "status"),
            TechnicianName = Text(r, "technician_name"),
            CreatedAt = Text(r, "created_at")
        }, new SqlParameter("@UserId", userId));
    }

    public List<MaintenanceUpdateItem> GetTenantMaintenanceUpdates(int userId)
    {
        const string sql = """
            SELECT MU.ticket_id, U.full_name AS updated_by,
                   MU.status, MU.update_note, MU.updated_at
            FROM MAINTENANCE_UPDATE MU
            JOIN MAINTENANCE_TICKET MT ON MU.ticket_id = MT.ticket_id
            LEFT JOIN [USER] U ON MU.updated_by_user_id = U.user_id
            WHERE MT.submitted_by_user_id = @UserId
            ORDER BY MU.updated_at DESC;
            """;

        return Read(sql, r => new MaintenanceUpdateItem
        {
            TicketId = Number(r, "ticket_id"),
            UpdatedBy = Text(r, "updated_by"),
            Status = Text(r, "status"),
            UpdateNote = Text(r, "update_note"),
            UpdatedAt = Text(r, "updated_at")
        }, new SqlParameter("@UserId", userId));
    }

    public void AddTenantMaintenanceTicket(
        int userId, int unitId, string title,
        string description, string priority)
    {
        if (userId <= 0 || unitId <= 0 ||
            string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(description) ||
            !new[] { "Low", "Medium", "High" }.Contains(priority))
            throw new InvalidOperationException("Invalid request data.");

        using var con = new SqlConnection(_connectionString);
        con.Open();
        using var tx = con.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string check = """
                SELECT COUNT(*) FROM LEASE_CONTRACT WITH (UPDLOCK, HOLDLOCK)
                WHERE tenant_user_id=@UserId AND unit_id=@UnitId
                  AND UPPER(LTRIM(RTRIM(status)))='ACTIVE'
                  AND CAST(start_date AS date)<=CAST(GETDATE() AS date)
                  AND (end_date IS NULL OR CAST(end_date AS date)>=CAST(GETDATE() AS date));
                """;

            using var checkCmd = new SqlCommand(check, con, tx);
            checkCmd.Parameters.AddWithValue("@UserId", userId);
            checkCmd.Parameters.AddWithValue("@UnitId", unitId);

            if (Convert.ToInt32(checkCmd.ExecuteScalar()) == 0)
                throw new InvalidOperationException("This unit is not leased by you.");

            const string ids = """
                SELECT
                (SELECT ISNULL(MAX(ticket_id),0)+1 FROM MAINTENANCE_TICKET WITH (UPDLOCK,HOLDLOCK)),
                (SELECT ISNULL(MAX(update_id),0)+1 FROM MAINTENANCE_UPDATE WITH (UPDLOCK,HOLDLOCK));
                """;

            using var idCmd = new SqlCommand(ids, con, tx);
            using var reader = idCmd.ExecuteReader();
            reader.Read();
            int ticketId = reader.GetInt32(0);
            int updateId = reader.GetInt32(1);
            reader.Close();

            const string insert = """
                INSERT INTO MAINTENANCE_TICKET
                (ticket_id, unit_id, submitted_by_user_id, technician_id,
                 title, description, priority, status, created_at)
                VALUES
                (@TicketId, @UnitId, @UserId, NULL,
                 @Title, @Description, @Priority, 'Open', GETDATE());

                INSERT INTO MAINTENANCE_UPDATE
                (update_id, ticket_id, updated_by_user_id, status, update_note, updated_at)
                VALUES
                (@UpdateId, @TicketId, @UserId, 'Open',
                 'Maintenance request submitted by tenant.', GETDATE());
                """;

            using var cmd = new SqlCommand(insert, con, tx);
            cmd.Parameters.AddWithValue("@TicketId", ticketId);
            cmd.Parameters.AddWithValue("@UpdateId", updateId);
            cmd.Parameters.AddWithValue("@UnitId", unitId);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Title", title.Trim());
            cmd.Parameters.AddWithValue("@Description", description.Trim());
            cmd.Parameters.AddWithValue("@Priority", priority);
            cmd.ExecuteNonQuery();
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<LeaseItem> GetTenantLeases(int tenantUserId)
    {
        const string sql = """
            SELECT L.lease_id, L.unit_id, U.full_name,
                   C.unit_number, C.unit_type, F.floor_name,
                   L.start_date, L.end_date, L.monthly_rent,
                   L.deposit_amount, L.status
            FROM LEASE_CONTRACT L
            JOIN [USER] U ON L.tenant_user_id = U.user_id
            JOIN COMMERCIAL_UNIT C ON L.unit_id = C.unit_id
            JOIN MALL_FLOOR F ON C.floor_id = F.floor_id
            WHERE L.tenant_user_id = @UserId
            ORDER BY L.start_date DESC, L.lease_id DESC;
            """;

        return Read(sql, r => new LeaseItem
        {
            LeaseId = Number(r, "lease_id"),
            UnitId = Number(r, "unit_id"),
            TenantName = Text(r, "full_name"),
            UnitNumber = Text(r, "unit_number"),
            UnitType = Text(r, "unit_type"),
            FloorName = Text(r, "floor_name"),
            StartDate = Date(r, "start_date"),
            EndDate = Date(r, "end_date"),
            MonthlyRent = Amount(r, "monthly_rent"),
            DepositAmount = Amount(r, "deposit_amount"),
            Status = Text(r, "status")
        }, new SqlParameter("@UserId", tenantUserId));
    }

    public UserItem GetTenantProfile(int tenantUserId)
    {
        const string sql = """
            SELECT user_id, full_name, email, role, phone, status
            FROM [USER]
            WHERE user_id=@Id
              AND role='Store Manager/Tenant'
              AND status='Active';
            """;

        return Read(sql, r => new UserItem
        {
            UserId = Number(r, "user_id"),
            FullName = Text(r, "full_name"),
            Email = Text(r, "email"),
            Role = Text(r, "role"),
            Phone = Text(r, "phone"),
            Status = Text(r, "status")
        }, new SqlParameter("@Id", tenantUserId)).FirstOrDefault() ?? new UserItem();
    }

    public bool UpdateTenantProfile(int tenantUserId, UserItem profile)
    {
        if (tenantUserId <= 0 || string.IsNullOrWhiteSpace(profile.FullName) ||
            string.IsNullOrWhiteSpace(profile.Email))
            throw new InvalidOperationException("Invalid profile data.");

        using var con = new SqlConnection(_connectionString);
        con.Open();
        using var tx = con.BeginTransaction(IsolationLevel.Serializable);

        try
        {
            const string check = """
                SELECT COUNT(1) FROM [USER] WITH (UPDLOCK,HOLDLOCK)
                WHERE email=@Email AND user_id<>@Id;
                """;

            using var checkCmd = new SqlCommand(check, con, tx);
            checkCmd.Parameters.Add("@Email", SqlDbType.VarChar, 120).Value = profile.Email.Trim();
            checkCmd.Parameters.Add("@Id", SqlDbType.Int).Value = tenantUserId;

            if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                throw new InvalidOperationException("This email is already used.");

            const string sql = """
                UPDATE [USER]
                SET full_name=@Name, email=@Email, phone=@Phone
                WHERE user_id=@Id
                  AND role='Store Manager/Tenant'
                  AND status='Active';
                """;

            using var cmd = new SqlCommand(sql, con, tx);
            cmd.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = profile.FullName.Trim();
            cmd.Parameters.Add("@Email", SqlDbType.VarChar, 120).Value = profile.Email.Trim();
            cmd.Parameters.Add("@Phone", SqlDbType.VarChar, 20).Value =
                string.IsNullOrWhiteSpace(profile.Phone) ? DBNull.Value : profile.Phone.Trim();
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = tenantUserId;

            int rows = cmd.ExecuteNonQuery();
            tx.Commit();
            return rows == 1;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public List<TenantNotificationItem> GetTenantNotifications(int tenantUserId)
    {
        const string sql = """
            SELECT TOP (100) N.*
            FROM
            (
                SELECT
                    'Billing' AS category,
                    CASE WHEN I.due_date < CAST(GETDATE() AS date)
                         THEN 'Rent invoice overdue' ELSE 'Rent invoice due soon' END AS title,
                    CONCAT('Invoice #',I.invoice_id,' for unit ',C.unit_number,
                           ' is ',I.status,'. Total: EGP ',I.total_amount) AS message,
                    CAST(I.due_date AS datetime) AS occurred_at,
                    CASE WHEN I.due_date < CAST(GETDATE() AS date)
                         THEN 'Urgent' ELSE 'Warning' END AS severity,
                    CONCAT('Invoice #',I.invoice_id) AS reference,
                    '/Tenant/Invoices' AS target_page
                FROM RENT_INVOICE I
                JOIN LEASE_CONTRACT L ON I.lease_id=L.lease_id
                JOIN COMMERCIAL_UNIT C ON L.unit_id=C.unit_id
                WHERE L.tenant_user_id=@Id
                  AND UPPER(LTRIM(RTRIM(I.status))) IN ('UNPAID','PENDING','OVERDUE')
                  AND I.due_date <= DATEADD(day,7,CAST(GETDATE() AS date))

                UNION ALL

                SELECT
                    'Payment','Payment recorded',
                    CONCAT('Payment #',P.payment_id,' of EGP ',P.amount,
                           ' was recorded for invoice #',I.invoice_id),
                    CAST(P.payment_date AS datetime),
                    CASE
                        WHEN UPPER(LTRIM(RTRIM(P.payment_status)))
                             IN ('COMPLETED','SUCCESS','PAID')
                        THEN 'Success'
                        ELSE 'Info'
                    END,
                    CONCAT('Payment #',P.payment_id),
                    '/Tenant/Invoices'
                FROM PAYMENT P
                JOIN RENT_INVOICE I ON P.invoice_id=I.invoice_id
                JOIN LEASE_CONTRACT L ON I.lease_id=L.lease_id
                WHERE L.tenant_user_id=@Id AND P.payment_date IS NOT NULL

                UNION ALL

                SELECT
                    'Maintenance','Maintenance request updated',
                    CONCAT('Request #',M.ticket_id,' for unit ',C.unit_number,
                           ' updated to ',U.status,'. ',ISNULL(U.update_note,'')),
                    TRY_CONVERT(datetime,U.updated_at,120),
                    'Info',
                    CONCAT('Request #',M.ticket_id),
                    '/Tenant/Maintenance'
                FROM MAINTENANCE_UPDATE U
                JOIN MAINTENANCE_TICKET M ON U.ticket_id=M.ticket_id
                JOIN COMMERCIAL_UNIT C ON M.unit_id=C.unit_id
                WHERE M.submitted_by_user_id=@Id
                  AND U.updated_by_user_id<>@Id

                UNION ALL

                SELECT
                    'Lease','Lease expiry approaching',
                    CONCAT('Contract #',L.lease_id,' for unit ',C.unit_number,
                           ' ends on ',CONVERT(varchar(10),L.end_date,23)),
                    CAST(L.end_date AS datetime),
                    CASE WHEN L.end_date<=DATEADD(day,7,CAST(GETDATE() AS date))
                         THEN 'Urgent' ELSE 'Warning' END,
                    CONCAT('Contract #',L.lease_id),
                    '/Tenant/Lease'
                FROM LEASE_CONTRACT L
                JOIN COMMERCIAL_UNIT C ON L.unit_id=C.unit_id
                WHERE L.tenant_user_id=@Id
                  AND UPPER(LTRIM(RTRIM(L.status)))='ACTIVE'
                  AND L.end_date BETWEEN CAST(GETDATE() AS date)
                      AND DATEADD(day,30,CAST(GETDATE() AS date))

                UNION ALL

                SELECT
                    'Inventory','Low stock alert',
                    CONCAT(S.product_name,' in unit ',C.unit_number,
                           ' has ',S.stock_quantity,' items remaining. Reorder level: ',
                           S.reorder_level),
                    CAST(GETDATE() AS datetime),
                    'Warning',
                    CONCAT('Product #',S.product_id),
                    '/Tenant/Store'
                FROM STORE_PRODUCT S
                JOIN COMMERCIAL_UNIT C ON S.unit_id=C.unit_id
                WHERE S.stock_quantity<=S.reorder_level
                  AND EXISTS
                  (
                      SELECT 1 FROM LEASE_CONTRACT L
                      WHERE L.tenant_user_id=@Id
                        AND L.unit_id=S.unit_id
                        AND L.status='Active'
                        AND CAST(L.start_date AS date)<=CAST(GETDATE() AS date)
                        AND (L.end_date IS NULL OR CAST(L.end_date AS date)>=CAST(GETDATE() AS date))
                  )
            ) N
            WHERE N.occurred_at IS NOT NULL
            ORDER BY N.occurred_at DESC;
            """;

        return Read(sql, r => new TenantNotificationItem
        {
            Category = Text(r, "category"),
            Title = Text(r, "title"),
            Message = Text(r, "message"),
            OccurredAt = Convert.ToDateTime(r["occurred_at"]),
            Severity = Text(r, "severity"),
            Reference = Text(r, "reference"),
            TargetPage = Text(r, "target_page")
        }, new SqlParameter("@Id", tenantUserId));
    }

    public List<AdminNotificationItem> GetAdminNotifications()
    {
        const string sql = """
        SELECT TOP (100) N.*
        FROM
        (
            SELECT 'Finance' AS category,
                CASE WHEN I.due_date < CAST(GETDATE() AS date)
                    THEN 'Overdue Invoice' ELSE 'Invoice Due Soon' END AS title,
                CONCAT('Invoice #',I.invoice_id,' | Tenant: ',U.full_name,
                    ' | Unit: ',C.unit_number,' | EGP ',I.total_amount) AS message,
                CAST(I.due_date AS datetime) AS occurred_at,
                CASE WHEN I.due_date < CAST(GETDATE() AS date)
                    THEN 'Urgent' ELSE 'Warning' END AS severity,
                CONCAT('Invoice #',I.invoice_id) AS reference,
                '/Admin/Finance' AS target_page
            FROM RENT_INVOICE I
            JOIN LEASE_CONTRACT L ON I.lease_id=L.lease_id
            JOIN [USER] U ON L.tenant_user_id=U.user_id
            JOIN COMMERCIAL_UNIT C ON L.unit_id=C.unit_id
            WHERE UPPER(LTRIM(RTRIM(I.status))) IN ('UNPAID','PENDING','OVERDUE')
              AND I.due_date <= DATEADD(day,7,CAST(GETDATE() AS date))

            UNION ALL

            SELECT 'Maintenance','Open Maintenance Request',
                CONCAT('Ticket #',M.ticket_id,' | ',M.title,
                    ' | Unit: ',C.unit_number,' | Tenant: ',U.full_name),
                TRY_CONVERT(datetime,M.created_at,120),
                CASE WHEN UPPER(M.priority)='HIGH'
                    THEN 'Urgent' ELSE 'Warning' END,
                CONCAT('Ticket #',M.ticket_id),
                '/Admin/Operations'
            FROM MAINTENANCE_TICKET M
            JOIN COMMERCIAL_UNIT C ON M.unit_id=C.unit_id
            JOIN [USER] U ON M.submitted_by_user_id=U.user_id
            WHERE UPPER(LTRIM(RTRIM(M.status)))
                NOT IN ('COMPLETED','CLOSED','CANCELLED')

            UNION ALL

            SELECT 'Lease','Lease Expiry Approaching',
                CONCAT('Contract #',L.lease_id,' | Tenant: ',U.full_name,
                    ' | Unit: ',C.unit_number),
                CAST(L.end_date AS datetime),
                CASE WHEN L.end_date<=DATEADD(day,7,CAST(GETDATE() AS date))
                    THEN 'Urgent' ELSE 'Warning' END,
                CONCAT('Contract #',L.lease_id),
                '/Admin/Leasing'
            FROM LEASE_CONTRACT L
            JOIN [USER] U ON L.tenant_user_id=U.user_id
            JOIN COMMERCIAL_UNIT C ON L.unit_id=C.unit_id
            WHERE UPPER(LTRIM(RTRIM(L.status)))='ACTIVE'
              AND L.end_date BETWEEN CAST(GETDATE() AS date)
                  AND DATEADD(day,30,CAST(GETDATE() AS date))

            UNION ALL

            SELECT 'Inventory','Low Stock Alert',
                CONCAT(S.product_name,' | Unit: ',C.unit_number,
                    ' | Remaining: ',S.stock_quantity,
                    ' | Reorder level: ',S.reorder_level),
                CAST(GETDATE() AS datetime),
                'Warning',
                CONCAT('Product #',S.product_id),
                '/Admin/Retail'
            FROM STORE_PRODUCT S
            JOIN COMMERCIAL_UNIT C ON S.unit_id=C.unit_id
            WHERE S.stock_quantity<=S.reorder_level

            UNION ALL

            SELECT 'Payment','Payment Received',
                CONCAT('Payment #',P.payment_id,' | EGP ',P.amount,
                    ' | Invoice #',P.invoice_id),
                CAST(P.payment_date AS datetime),
                'Success',
                CONCAT('Payment #',P.payment_id),
                '/Admin/Finance'
            FROM PAYMENT P
            WHERE P.payment_date>=DATEADD(day,-7,GETDATE())
              AND UPPER(LTRIM(RTRIM(P.payment_status)))
                  IN ('COMPLETED','SUCCESS','PAID')
        ) N
        WHERE N.occurred_at IS NOT NULL
        ORDER BY N.occurred_at DESC;
        """;
        return Read(sql, r => new AdminNotificationItem
        {
            Category = Text(r, "category"),
            Title = Text(r, "title"),
            Message = Text(r, "message"),
            OccurredAt = Convert.ToDateTime(r["occurred_at"]),
            Severity = Text(r, "severity"),
            Reference = Text(r, "reference"),
            TargetPage = Text(r, "target_page")
        });
    }

}
