using System.Data;
using Microsoft.Data.SqlClient;

namespace Mall_Mangement_System.Data;

public class FinanceDatabase
{
    private readonly string _connectionString;

    public FinanceDatabase(IConfiguration configuration)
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

    private List<T> Read<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        using var connection = Open();
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddRange(parameters);
        using var reader = command.ExecuteReader();

        var result = new List<T>();

        while (reader.Read())
        {
            result.Add(map(reader));
        }

        return result;
    }

    private static int Number(SqlDataReader r, string name)
    {
        if (r[name] == DBNull.Value)
        {
            return 0;
        }
        else
        {
            return Convert.ToInt32(r[name]);
        }
    }

    private static decimal Amount(SqlDataReader r, string name)
    {
        if (r[name] == DBNull.Value)
        {
            return 0m;
        }
        else
        {
            return Convert.ToDecimal(r[name]);
        }
    }

    private static string Text(SqlDataReader r, string name)
    {
        if (r[name] == DBNull.Value)
        {
            return "";
        }
        else
        {
            return Convert.ToString(r[name]) ?? "";
        }
    }

    private static string Date(SqlDataReader r, string name)
    {
        if (r[name] == DBNull.Value)
        {
            return "";
        }
        else
        {
            return Convert.ToDateTime(r[name]).ToString("yyyy-MM-dd");
        }
    }

    private static void AddMoney(SqlCommand cmd, string name, decimal value)
    {
        var p = cmd.Parameters.Add(name, SqlDbType.Decimal);
        p.Precision = 10;
        p.Scale = 2;
        p.Value = value;
    }

    public List<FinanceInvoiceItem> GetInvoices()
    {
        const string sql = """
            SELECT RI.invoice_id, RI.lease_id, U.full_name,
                CU.unit_number, RI.billing_month,
                RI.rent_amount, RI.utility_amount,
                RI.total_amount, RI.due_date,
                COALESCE(P.PaidAmount,0) AS paid_amount,
                CASE
                    WHEN COALESCE(P.PaidAmount,0) >=
                            COALESCE(RI.total_amount,0) THEN 'Paid'
                    WHEN RI.due_date < CAST(GETDATE() AS DATE)
                            THEN 'Overdue'
                    WHEN COALESCE(P.PaidAmount,0) > 0
                            THEN 'Partially Paid'
                    ELSE 'Unpaid'
                END AS display_status
            FROM RENT_INVOICE RI
            JOIN LEASE_CONTRACT LC ON RI.lease_id=LC.lease_id
            JOIN [USER] U ON LC.tenant_user_id=U.user_id
            JOIN COMMERCIAL_UNIT CU ON LC.unit_id=CU.unit_id
            OUTER APPLY
            (
                SELECT SUM(amount) AS PaidAmount
                FROM PAYMENT
                WHERE invoice_id=RI.invoice_id
                AND payment_status='Completed'
            ) P
            ORDER BY RI.billing_month DESC, RI.invoice_id DESC;
            """;

        return Read(sql, r =>
        {
            decimal total = Amount(r, "total_amount");
            decimal paid = Amount(r, "paid_amount");

            return new FinanceInvoiceItem
            {
                InvoiceId = Number(r, "invoice_id"),
                LeaseId = Number(r, "lease_id"),
                TenantName = Text(r, "full_name"),
                UnitNumber = Text(r, "unit_number"),
                BillingMonth = Date(r, "billing_month"),
                RentAmount = Amount(r, "rent_amount"),
                UtilityAmount = Amount(r, "utility_amount"),
                TotalAmount = total,
                PaidAmount = paid,
                Balance = Math.Max(0m, total - paid),
                DueDate = Date(r, "due_date"),
                Status = Text(r, "display_status")
            };
        });
    }

    public List<FinancePaymentItem> GetPayments()
    {
        const string sql = """
            SELECT P.payment_id, P.invoice_id, P.payment_date,
                P.amount, P.payment_method,
                P.transaction_reference, P.payment_status,
                U.full_name, CU.unit_number
            FROM PAYMENT P
            JOIN RENT_INVOICE RI ON P.invoice_id=RI.invoice_id
            JOIN LEASE_CONTRACT LC ON RI.lease_id=LC.lease_id
            JOIN [USER] U ON LC.tenant_user_id=U.user_id
            JOIN COMMERCIAL_UNIT CU ON LC.unit_id=CU.unit_id
            ORDER BY P.payment_id DESC;
            """;

        return Read(sql, r => new FinancePaymentItem
        {
            PaymentId = Number(r, "payment_id"),
            InvoiceId = Number(r, "invoice_id"),
            PaymentDate = Date(r, "payment_date"),
            Amount = Amount(r, "amount"),
            PaymentMethod = Text(r, "payment_method"),
            TransactionReference = Text(r, "transaction_reference"),
            PaymentStatus = Text(r, "payment_status"),
            TenantName = Text(r, "full_name"),
            UnitNumber = Text(r, "unit_number")
        });
    }

    public List<FinanceUtilityItem> GetUtilityReadings()
    {
        const string sql = """
            SELECT UR.reading_id, UR.invoice_id,
                UR.utility_type, UR.previous_reading,
                UR.current_reading, UR.consumption,
                UR.reading_date, U.full_name,
                CU.unit_number
            FROM UTILITY_READING UR
            JOIN RENT_INVOICE RI ON UR.invoice_id=RI.invoice_id
            JOIN LEASE_CONTRACT LC ON RI.lease_id=LC.lease_id
            JOIN [USER] U ON LC.tenant_user_id=U.user_id
            JOIN COMMERCIAL_UNIT CU ON LC.unit_id=CU.unit_id
            ORDER BY UR.reading_id DESC;
            """;

        return Read(sql, r => new FinanceUtilityItem
        {
            ReadingId = Number(r, "reading_id"),
            InvoiceId = Number(r, "invoice_id"),
            UtilityType = Text(r, "utility_type"),
            PreviousReading = Amount(r, "previous_reading"),
            CurrentReading = Amount(r, "current_reading"),
            Consumption = Amount(r, "consumption"),
            ReadingDate = Date(r, "reading_date"),
            TenantName = Text(r, "full_name"),
            UnitNumber = Text(r, "unit_number")
        });
    }

    public List<FinanceLeaseOption> GetActiveLeases()
    {
        const string sql = """
            SELECT LC.lease_id, LC.monthly_rent,
                U.full_name, CU.unit_number
            FROM LEASE_CONTRACT LC
            JOIN [USER] U ON LC.tenant_user_id=U.user_id
            JOIN COMMERCIAL_UNIT CU ON LC.unit_id=CU.unit_id
            WHERE LC.status='Active'
            ORDER BY LC.lease_id DESC;
            """;

        return Read(sql, r => new FinanceLeaseOption
        {
            LeaseId = Number(r, "lease_id"),
            MonthlyRent = Amount(r, "monthly_rent"),
            Label = $"Lease #{Number(r, "lease_id")} | " +
                    $"{Text(r, "full_name")} | Unit {Text(r, "unit_number")}"
        });
    }

    public List<FinanceInvoiceOption> GetInvoiceOptions(bool onlyOutstanding)
    {
        const string sql = """
            SELECT RI.invoice_id, RI.total_amount,
                COALESCE(P.PaidAmount,0) AS paid_amount,
                U.full_name, CU.unit_number
            FROM RENT_INVOICE RI
            JOIN LEASE_CONTRACT LC ON RI.lease_id=LC.lease_id
            JOIN [USER] U ON LC.tenant_user_id=U.user_id
            JOIN COMMERCIAL_UNIT CU ON LC.unit_id=CU.unit_id
            OUTER APPLY
            (
                SELECT SUM(amount) AS PaidAmount
                FROM PAYMENT
                WHERE invoice_id=RI.invoice_id
                AND payment_status='Completed'
            ) P
            WHERE (@OnlyOutstanding=0 OR
                COALESCE(RI.total_amount,0)-COALESCE(P.PaidAmount,0)>0)
            ORDER BY RI.invoice_id DESC;
            """;

        return Read(sql, r =>
        {
            decimal total = Amount(r, "total_amount");
            decimal paid = Amount(r, "paid_amount");
            decimal balance = Math.Max(0m, total - paid);
            int id = Number(r, "invoice_id");
            string tenant = Text(r, "full_name");
            string unit = Text(r, "unit_number");

            return new FinanceInvoiceOption
            {
                InvoiceId = id,
                Balance = balance,
                Label = $"Invoice #{id} | {tenant} | Unit {unit} | " +
                        $"Balance EGP {balance:N2}"
            };
        }, new SqlParameter("@OnlyOutstanding", SqlDbType.Bit)
        {
            Value = onlyOutstanding
        });
    }

    public void GenerateInvoice(FinanceInvoiceInput input)
    {
        if (input.LeaseId <= 0 || input.BillingMonth == default)
        {
            throw new InvalidOperationException("Select a valid lease and billing month.");
        }

        if (input.UtilityAmount < 0 || input.UtilityAmount > 99999999.99m)
        {
            throw new InvalidOperationException("Invalid utility amount.");
        }

        DateTime month = new DateTime(
            input.BillingMonth.Year,
            input.BillingMonth.Month, 1);

        DateTime monthEnd = month.AddMonths(1).AddDays(-1);
        DateTime dueDate = input.DueDate.Date;

        if (dueDate < month)
        {
            throw new InvalidOperationException("Due date cannot be before the billing month.");
        }

        using var connection = Open();
        using var transaction = connection.BeginTransaction(
            IsolationLevel.Serializable);

        decimal rent;
        DateTime? startDate;
        DateTime? endDate;
        string leaseStatus;

        using (var cmd = new SqlCommand("""
            SELECT monthly_rent, start_date, end_date, status
            FROM LEASE_CONTRACT WITH (UPDLOCK,HOLDLOCK)
            WHERE lease_id=@LeaseId;
            """, connection, transaction))
        {
            cmd.Parameters.Add("@LeaseId", SqlDbType.Int).Value = input.LeaseId;

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                throw new InvalidOperationException("Lease contract not found.");
            }

            rent = Amount(reader, "monthly_rent");

            if (reader["start_date"] == DBNull.Value)
            {
                startDate = null;
            }
            else
            {
                startDate = Convert.ToDateTime(reader["start_date"]);
            }

            if (reader["end_date"] == DBNull.Value)
            {
                endDate = null;
            }
            else
            {
                endDate = Convert.ToDateTime(reader["end_date"]);
            }

            leaseStatus = Text(reader, "status");
        }

        if (leaseStatus != "Active")
        {
            throw new InvalidOperationException("Only active leases can be invoiced.");
        }

        if (!startDate.HasValue || !endDate.HasValue ||
            startDate.Value.Date > monthEnd ||
            endDate.Value.Date < month)
        {
            throw new InvalidOperationException("The lease is not active during this billing month.");
        }

        if (rent <= 0)
        {
            throw new InvalidOperationException("The lease has an invalid monthly rent.");
        }

        using (var duplicate = new SqlCommand("""
            SELECT COUNT(*) FROM RENT_INVOICE WITH (UPDLOCK,HOLDLOCK)
            WHERE lease_id=@LeaseId AND billing_month=@Month;
            """, connection, transaction))
        {
            duplicate.Parameters.Add("@LeaseId", SqlDbType.Int).Value = input.LeaseId;
            duplicate.Parameters.Add("@Month", SqlDbType.Date).Value = month;

            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
            {
                throw new InvalidOperationException("An invoice already exists for this lease and month.");
            }
        }

        int newId;

        using (var idCommand = new SqlCommand("""
            SELECT ISNULL(MAX(invoice_id),0)+1
            FROM RENT_INVOICE WITH (UPDLOCK,HOLDLOCK);
            """, connection, transaction))
        {
            newId = Convert.ToInt32(idCommand.ExecuteScalar());
        }

        string status;

        if (dueDate < DateTime.Today)
        {
            status = "Overdue";
        }
        else
        {
            status = "Unpaid";
        }

        using (var insert = new SqlCommand("""
            INSERT INTO RENT_INVOICE
            (invoice_id,lease_id,billing_month,rent_amount,
            utility_amount,total_amount,due_date,status)
            VALUES
            (@Id,@LeaseId,@Month,@Rent,@Utility,@Total,@DueDate,@Status);
            """, connection, transaction))
        {
            insert.Parameters.Add("@Id", SqlDbType.Int).Value = newId;
            insert.Parameters.Add("@LeaseId", SqlDbType.Int).Value = input.LeaseId;
            insert.Parameters.Add("@Month", SqlDbType.Date).Value = month;
            AddMoney(insert, "@Rent", rent);
            AddMoney(insert, "@Utility", input.UtilityAmount);
            AddMoney(insert, "@Total", rent + input.UtilityAmount);
            insert.Parameters.Add("@DueDate", SqlDbType.Date).Value = dueDate;
            insert.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = status;

            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    public void RecordPayment(FinancePaymentInput input)
    {
        if (input.InvoiceId <= 0 || input.Amount <= 0 ||
            input.Amount > 99999999.99m)
        {
            throw new InvalidOperationException("Enter a valid invoice and payment amount.");
        }

        string[] methods =
        {
            "Cash", "Bank Transfer", "Credit Card",
            "Cheque", "Mobile Wallet"
        };

        string method = input.PaymentMethod.Trim();

        if (!methods.Contains(method, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Select a valid payment method.");
        }

        if (input.PaymentDate == default ||
            input.PaymentDate.Date > DateTime.Today)
        {
            throw new InvalidOperationException("Invalid payment date.");
        }

        string? reference;

        if (string.IsNullOrWhiteSpace(input.TransactionReference))
        {
            reference = null;
        }
        else
        {
            reference = input.TransactionReference.Trim();
        }

        if (reference?.Length > 50)
        {
            throw new InvalidOperationException("Transaction reference cannot exceed 50 characters.");
        }

        using var connection = Open();
        using var transaction = connection.BeginTransaction(
            IsolationLevel.Serializable);

        decimal total;
        DateTime? dueDate;

        using (var cmd = new SqlCommand("""
            SELECT total_amount,due_date
            FROM RENT_INVOICE WITH (UPDLOCK,HOLDLOCK)
            WHERE invoice_id=@InvoiceId;
            """, connection, transaction))
        {
            cmd.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = input.InvoiceId;

            using var reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                throw new InvalidOperationException("Invoice not found.");
            }

            total = Amount(reader, "total_amount");

            if (reader["due_date"] == DBNull.Value)
            {
                dueDate = null;
            }
            else
            {
                dueDate = Convert.ToDateTime(reader["due_date"]);
            }
        }

        if (total <= 0)
        {
            throw new InvalidOperationException("Invoice has an invalid total amount.");
        }

        decimal paid;

        using (var cmd = new SqlCommand("""
            SELECT COALESCE(SUM(amount),0)
            FROM PAYMENT WITH (UPDLOCK,HOLDLOCK)
            WHERE invoice_id=@InvoiceId AND payment_status='Completed';
            """, connection, transaction))
        {
            cmd.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = input.InvoiceId;
            paid = Convert.ToDecimal(cmd.ExecuteScalar());
        }

        decimal balance = Math.Max(0m, total - paid);

        if (balance <= 0)
        {
            throw new InvalidOperationException("This invoice is already fully paid.");
        }

        if (input.Amount > balance)
        {
            throw new InvalidOperationException(
                $"Payment exceeds the outstanding balance of EGP {balance:N2}.");
        }

        if (reference != null)
        {
            using var duplicate = new SqlCommand("""
                SELECT COUNT(*) FROM PAYMENT WITH (UPDLOCK,HOLDLOCK)
                WHERE transaction_reference=@Reference;
                """, connection, transaction);

            duplicate.Parameters.Add("@Reference", SqlDbType.VarChar, 50).Value = reference;

            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
            {
                throw new InvalidOperationException("This transaction reference already exists.");
            }
        }

        int newId;

        using (var idCommand = new SqlCommand("""
            SELECT ISNULL(MAX(payment_id),0)+1
            FROM PAYMENT WITH (UPDLOCK,HOLDLOCK);
            """, connection, transaction))
        {
            newId = Convert.ToInt32(idCommand.ExecuteScalar());
        }

        using (var insert = new SqlCommand("""
            INSERT INTO PAYMENT
            (payment_id,invoice_id,payment_date,amount,
            payment_method,transaction_reference,payment_status)
            VALUES
            (@Id,@InvoiceId,@Date,@Amount,@Method,@Reference,'Completed');
            """, connection, transaction))
        {
            insert.Parameters.Add("@Id", SqlDbType.Int).Value = newId;
            insert.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = input.InvoiceId;
            insert.Parameters.Add("@Date", SqlDbType.Date).Value = input.PaymentDate.Date;
            AddMoney(insert, "@Amount", input.Amount);
            insert.Parameters.Add("@Method", SqlDbType.VarChar, 30).Value = method;
            insert.Parameters.Add("@Reference", SqlDbType.VarChar, 50).Value =
                (object?)reference ?? DBNull.Value;

            insert.ExecuteNonQuery();
        }

        decimal newPaid = paid + input.Amount;

        string invoiceStatus;

        if (newPaid >= total)
        {
            invoiceStatus = "Paid";
        }
        else if (dueDate.HasValue && dueDate.Value.Date < DateTime.Today)
        {
            invoiceStatus = "Overdue";
        }
        else
        {
            invoiceStatus = "Partially Paid";
        }

        using (var update = new SqlCommand("""
            UPDATE RENT_INVOICE SET status=@Status
            WHERE invoice_id=@InvoiceId;
            """, connection, transaction))
        {
            update.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = invoiceStatus;
            update.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = input.InvoiceId;
            update.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    public void AddUtilityReading(FinanceUtilityInput input)
    {
        if (input.InvoiceId <= 0 ||
            input.PreviousReading < 0 ||
            input.CurrentReading < input.PreviousReading ||
            input.CurrentReading > 9999999999.99m)
        {
            throw new InvalidOperationException("Enter valid meter readings.");
        }

        string[] types = { "Electricity", "Water" };

        string type = types.FirstOrDefault(x =>
            x.Equals(input.UtilityType, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("Select Electricity or Water.");

        if (input.ReadingDate == default ||
            input.ReadingDate.Date > DateTime.Today)
        {
            throw new InvalidOperationException("Invalid reading date.");
        }

        using var connection = Open();
        using var transaction = connection.BeginTransaction(
            IsolationLevel.Serializable);

        using (var invoiceCheck = new SqlCommand("""
            SELECT COUNT(*) FROM RENT_INVOICE WITH (UPDLOCK,HOLDLOCK)
            WHERE invoice_id=@InvoiceId;
            """, connection, transaction))
        {
            invoiceCheck.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = input.InvoiceId;

            if (Convert.ToInt32(invoiceCheck.ExecuteScalar()) == 0)
            {
                throw new InvalidOperationException("Invoice not found.");
            }
        }

        using (var duplicate = new SqlCommand("""
            SELECT COUNT(*) FROM UTILITY_READING WITH (UPDLOCK,HOLDLOCK)
            WHERE invoice_id=@InvoiceId AND utility_type=@Type;
            """, connection, transaction))
        {
            duplicate.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = input.InvoiceId;
            duplicate.Parameters.Add("@Type", SqlDbType.VarChar, 30).Value = type;

            if (Convert.ToInt32(duplicate.ExecuteScalar()) > 0)
            {
                throw new InvalidOperationException(
                    "A reading of this type already exists for this invoice.");
            }
        }

        int newId;

        using (var idCommand = new SqlCommand("""
            SELECT ISNULL(MAX(reading_id),0)+1
            FROM UTILITY_READING WITH (UPDLOCK,HOLDLOCK);
            """, connection, transaction))
        {
            newId = Convert.ToInt32(idCommand.ExecuteScalar());
        }

        using (var insert = new SqlCommand("""
            INSERT INTO UTILITY_READING
            (reading_id,invoice_id,utility_type,previous_reading,
            current_reading,consumption,reading_date)
            VALUES
            (@Id,@InvoiceId,@Type,@Previous,@Current,@Consumption,@Date);
            """, connection, transaction))
        {
            insert.Parameters.Add("@Id", SqlDbType.Int).Value = newId;
            insert.Parameters.Add("@InvoiceId", SqlDbType.Int).Value = input.InvoiceId;
            insert.Parameters.Add("@Type", SqlDbType.VarChar, 30).Value = type;

            var previous = insert.Parameters.Add("@Previous", SqlDbType.Decimal);
            previous.Precision = 12;
            previous.Scale = 2;
            previous.Value = input.PreviousReading;

            var current = insert.Parameters.Add("@Current", SqlDbType.Decimal);
            current.Precision = 12;
            current.Scale = 2;
            current.Value = input.CurrentReading;

            var consumption = insert.Parameters.Add("@Consumption", SqlDbType.Decimal);
            consumption.Precision = 12;
            consumption.Scale = 2;
            consumption.Value = input.CurrentReading - input.PreviousReading;

            insert.Parameters.Add("@Date", SqlDbType.Date).Value = input.ReadingDate.Date;

            insert.ExecuteNonQuery();
        }

        transaction.Commit();
    }
}

public class FinanceInvoiceItem
{
    public int InvoiceId { get; set; }
    public int LeaseId { get; set; }
    public string TenantName { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string BillingMonth { get; set; } = "";
    public decimal RentAmount { get; set; }
    public decimal UtilityAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal Balance { get; set; }
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "";
}

public class FinancePaymentItem
{
    public int PaymentId { get; set; }
    public int InvoiceId { get; set; }
    public string TenantName { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string PaymentDate { get; set; } = "";
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string TransactionReference { get; set; } = "";
    public string PaymentStatus { get; set; } = "";
}

public class FinanceUtilityItem
{
    public int ReadingId { get; set; }
    public int InvoiceId { get; set; }
    public string TenantName { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string UtilityType { get; set; } = "";
    public decimal PreviousReading { get; set; }
    public decimal CurrentReading { get; set; }
    public decimal Consumption { get; set; }
    public string ReadingDate { get; set; } = "";
}

public class FinanceLeaseOption
{
    public int LeaseId { get; set; }
    public string Label { get; set; } = "";
    public decimal MonthlyRent { get; set; }
}

public class FinanceInvoiceOption
{
    public int InvoiceId { get; set; }
    public string Label { get; set; } = "";
    public decimal Balance { get; set; }
}

public class FinanceInvoiceInput
{
    public int LeaseId { get; set; }
    public DateTime BillingMonth { get; set; } =
        new(DateTime.Today.Year, DateTime.Today.Month, 1);
    public decimal UtilityAmount { get; set; }
    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(10);
}

public class FinancePaymentInput
{
    public int InvoiceId { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.Today;
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string TransactionReference { get; set; } = "";
}

public class FinanceUtilityInput
{
    public int InvoiceId { get; set; }
    public string UtilityType { get; set; } = "Electricity";
    public decimal PreviousReading { get; set; }
    public decimal CurrentReading { get; set; }
    public DateTime ReadingDate { get; set; } = DateTime.Today;
}