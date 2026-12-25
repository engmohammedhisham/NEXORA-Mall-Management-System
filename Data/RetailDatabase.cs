using System.Data;
using Mall_Mangement_System.Models;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Data;
public partial class RetailDatabase
{
    private readonly string _connectionString;
    public RetailDatabase(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MallManagementDB")
            ?? throw new InvalidOperationException("Database connection is missing.");
    }

    public List<ProductItem> GetProducts() => Read(
        "SELECT STORE_PRODUCT.product_id, STORE_PRODUCT.unit_id, COMMERCIAL_UNIT.unit_number, STORE_PRODUCT.product_name, STORE_PRODUCT.sku, STORE_PRODUCT.category, STORE_PRODUCT.unit_price, STORE_PRODUCT.stock_quantity, STORE_PRODUCT.reorder_level FROM STORE_PRODUCT JOIN COMMERCIAL_UNIT ON STORE_PRODUCT.unit_id=COMMERCIAL_UNIT.unit_id ORDER BY STORE_PRODUCT.product_id",
        r => new ProductItem { ProductId = N(r, "product_id"), UnitNumber = T(r, "unit_number"), ProductName = T(r, "product_name"), Sku = T(r, "sku"), Category = T(r, "category"), UnitPrice = D(r, "unit_price"), StockQuantity = N(r, "stock_quantity"), ReorderLevel = N(r, "reorder_level") });

    public List<SaleItem> GetSales() => Read(
        "SELECT sale_id, unit_number, full_name AS recorded_by, sale_date, payment_method, total_amount FROM SALES_TRANSACTION JOIN COMMERCIAL_UNIT ON SALES_TRANSACTION.unit_id=COMMERCIAL_UNIT.unit_id JOIN [USER] ON recorded_by_user_id=user_id ORDER BY sale_id DESC",
        r => new SaleItem { SaleId = N(r, "sale_id"), UnitNumber = T(r, "unit_number"), RecordedBy = T(r, "recorded_by"), SaleDate = Date(r, "sale_date"), PaymentMethod = T(r, "payment_method"), TotalAmount = D(r, "total_amount") });

    public List<RetailSaleDetail> GetSaleDetails() => Read(
        "SELECT sale_detail_id, SALES_TRANSACTION_DETAIL.sale_id, product_name, sku, quantity, unit_price_at_sale, line_total FROM SALES_TRANSACTION_DETAIL JOIN STORE_PRODUCT ON SALES_TRANSACTION_DETAIL.product_id=STORE_PRODUCT.product_id ORDER BY sale_detail_id DESC",
        r => new RetailSaleDetail { SaleDetailId = N(r, "sale_detail_id"), SaleId = N(r, "sale_id"), ProductName = T(r, "product_name"), Sku = T(r, "sku"), Quantity = N(r, "quantity"), UnitPrice = D(r, "unit_price_at_sale"), LineTotal = D(r, "line_total") });

    public List<PromotionItem> GetPromotions() => Read(
        "SELECT promotion_id, unit_number, full_name AS created_by, title, discount_type, discount_value, start_date, end_date, status FROM PROMOTION JOIN COMMERCIAL_UNIT ON PROMOTION.unit_id=COMMERCIAL_UNIT.unit_id JOIN [USER] ON created_by_user_id=user_id ORDER BY promotion_id DESC",
        r => new PromotionItem { PromotionId = N(r, "promotion_id"), UnitNumber = T(r, "unit_number"), CreatedBy = T(r, "created_by"), Title = T(r, "title"), DiscountType = T(r, "discount_type"), DiscountValue = D(r, "discount_value"), StartDate = Date(r, "start_date"), EndDate = Date(r, "end_date"), Status = T(r, "status") });

    public List<RetailUnitOption> GetUnits() => Read(
        "SELECT unit_id, unit_number, status FROM COMMERCIAL_UNIT ORDER BY unit_number",
        r => new RetailUnitOption { UnitId = N(r, "unit_id"), UnitNumber = T(r, "unit_number"), Status = T(r, "status") });

    public RetailProductRecord? GetProduct(int id) => Read(
        "SELECT product_id, unit_id, product_name, sku, category, unit_price, stock_quantity, reorder_level FROM STORE_PRODUCT WHERE product_id=@Id",
        r => new RetailProductRecord { ProductId = N(r, "product_id"), UnitId = N(r, "unit_id"), ProductName = T(r, "product_name"), Sku = T(r, "sku"), Category = T(r, "category"), UnitPrice = D(r, "unit_price"), StockQuantity = N(r, "stock_quantity"), ReorderLevel = N(r, "reorder_level") }, P("@Id", id)).FirstOrDefault();

    public RetailPromotionRecord? GetPromotion(int id) => Read(
        "SELECT promotion_id, unit_id, title, discount_type, discount_value, start_date, end_date, status FROM PROMOTION WHERE promotion_id=@Id",
        r => new RetailPromotionRecord { PromotionId = N(r, "promotion_id"), UnitId = N(r, "unit_id"), Title = T(r, "title"), DiscountType = T(r, "discount_type"), DiscountValue = D(r, "discount_value"), StartDate = Convert.ToDateTime(r["start_date"]), EndDate = Convert.ToDateTime(r["end_date"]), Status = T(r, "status") }, P("@Id", id)).FirstOrDefault();

    private List<T> Read<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        using var c = Open();
        using var q = new SqlCommand(sql, c);
        q.Parameters.AddRange(parameters);
        using var r = q.ExecuteReader();
        var rows = new List<T>();
        while (r.Read()) rows.Add(map(r));
        return rows;
    }

    private SqlConnection Open()
    {
        var c = new SqlConnection(_connectionString);
        c.Open();
        return c;
    }

    private static SqlParameter P(string name, int value) => new(name, SqlDbType.Int) { Value = value };
    private static int N(SqlDataReader r, string name) => r[name] == DBNull.Value ? 0 : Convert.ToInt32(r[name]);
    private static decimal D(SqlDataReader r, string name) => r[name] == DBNull.Value ? 0 : Convert.ToDecimal(r[name]);
    private static string T(SqlDataReader r, string name) => r[name] == DBNull.Value ? "" : Convert.ToString(r[name]) ?? "";
    private static string Date(SqlDataReader r, string name) => r[name] == DBNull.Value ? "" : Convert.ToDateTime(r[name]).ToString("yyyy-MM-dd");
}

public class RetailUnitOption
{
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = "";
    public string Status { get; set; } = "";
}

public class RetailProductRecord
{
    public int ProductId { get; set; }
    public int UnitId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int StockQuantity { get; set; }
    public int ReorderLevel { get; set; }
}

public class RetailPromotionRecord
{
    public int PromotionId { get; set; }
    public int UnitId { get; set; }
    public string Title { get; set; } = "";
    public string DiscountType { get; set; } = "Percentage";
    public decimal DiscountValue { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Active";
}

public class RetailSaleDetail
{
    public int SaleDetailId { get; set; }
    public int SaleId { get; set; }
    public string ProductName { get; set; } = "";
    public string Sku { get; set; } = "";
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
