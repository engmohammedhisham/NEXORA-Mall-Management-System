namespace Mall_Mangement_System.Models;

public class FloorItem
{
    public int FloorId { get; set; }
    public string FloorName { get; set; } = "";
    public int FloorNumber { get; set; }
    public string Zone { get; set; } = "";
}

public class UnitItem
{
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = "";
    public string UnitType { get; set; } = "";
    public string FloorName { get; set; } = "";
    public int FloorId { get; set; }
    public decimal AreaSqm { get; set; }
    public decimal BaseRent { get; set; }
    public string Status { get; set; } = "";
}

public class UserItem
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Role { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Status { get; set; } = "";
}

public class TechnicianItem
{
    public int TechnicianId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Specialization { get; set; } = "";
    public string Status { get; set; } = "";
}

public class LeaseItem
{
    public int LeaseId { get; set; }
    public int UnitId { get; set; }
    public string FloorName { get; set; } = "";
    public string UnitType { get; set; } = "";
    public string TenantName { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public decimal MonthlyRent { get; set; }
    public decimal DepositAmount { get; set; }
    public string Status { get; set; } = "";
}

public class InvoiceItem
{
    public int InvoiceId { get; set; }
    public string TenantName { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string BillingMonth { get; set; } = "";
    public decimal RentAmount { get; set; }
    public decimal UtilityAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string DueDate { get; set; } = "";
    public string Status { get; set; } = "";
}

public class PaymentItem
{
    public int PaymentId { get; set; }
    public int InvoiceId { get; set; }
    public string PaymentDate { get; set; } = "";
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; } = "";
    public string PaymentStatus { get; set; } = "";
}

public class UtilityReadingItem
{
    public int ReadingId { get; set; }
    public int InvoiceId { get; set; }
    public string UnitNumber { get; set; } = "";
    public string UtilityType { get; set; } = "";
    public decimal PreviousReading { get; set; }
    public decimal CurrentReading { get; set; }
    public decimal Consumption { get; set; }
    public string ReadingDate { get; set; } = "";
}

public class TicketItem
{
    public int TicketId { get; set; }
    public int UnitId { get; set; }
    public string Description { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string SubmittedBy { get; set; } = "";
    public string TechnicianName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Priority { get; set; } = "";
    public string Status { get; set; } = "";
    public string CreatedAt { get; set; } = "";
}

public class ProductItem
{
    public int ProductId { get; set; }
    public string StoreName { get; set; } = "";
    public string UnitNumber { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int ReorderLevel { get; set; }
}

public class SaleItem
{
    public int SaleId { get; set; }
    public string UnitNumber { get; set; } = "";
    public string RecordedBy { get; set; } = "";
    public string SaleDate { get; set; } = "";
    public string PaymentMethod { get; set; } = "";
    public decimal TotalAmount { get; set; }
}

public class PromotionItem
{
    public int PromotionId { get; set; }
    public string UnitNumber { get; set; } = "";
    public string CreatedBy { get; set; } = "";
    public string Title { get; set; } = "";
    public string DiscountType { get; set; } = "";
    public decimal DiscountValue { get; set; }
    public string StartDate { get; set; } = "";
    public string EndDate { get; set; } = "";
    public string Status { get; set; } = "";
}

public class DashboardCounts
{
    public int CommercialUnitCount { get; set; }
    public int FloorCount { get; set; }
    public int LeaseContractCount { get; set; }
    public int RentInvoiceCount { get; set; }
    public int MaintenanceTicketCount { get; set; }
    public int UserCount { get; set; }
    public int TechnicianCount { get; set; }
    public int PaymentCount { get; set; }
    public int UtilityReadingCount { get; set; }
    public int ProductCount { get; set; }
    public int SaleCount { get; set; }
    public int PromotionCount { get; set; }
    public int MaintenanceUpdateCount { get; set; }
    public int SaleDetailCount { get; set; }
    public int TotalSampleRows { get; set; }
    public int SpecializationCount { get; set; }
}