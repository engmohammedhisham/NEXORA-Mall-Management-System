
using System.Data;
using Microsoft.Data.SqlClient;

namespace Mall_Mangement_System.Data;

public partial class RetailDatabase
{
    public bool AddProduct(RetailProductRecord item)
    {
        using var c = Open();
        using var t = c.BeginTransaction(IsolationLevel.Serializable);
        using var q = new SqlCommand("INSERT INTO STORE_PRODUCT (product_id,unit_id,product_name,sku,category,unit_price,stock_quantity,reorder_level) VALUES (@Id,@Unit,@Name,@Sku,@Category,@Price,@Stock,@Reorder)", c, t);
        q.Parameters.Add("@Id", SqlDbType.Int).Value = NextId(c, t, "STORE_PRODUCT", "product_id");
        ProductParameters(q, item);
        var saved = q.ExecuteNonQuery() == 1;
        t.Commit();
        return saved;
    }

    public bool UpdateProduct(RetailProductRecord item)
    {
        using var c = Open();
        using var q = new SqlCommand("UPDATE STORE_PRODUCT SET unit_id=@Unit,product_name=@Name,sku=@Sku,category=@Category,unit_price=@Price,stock_quantity=@Stock,reorder_level=@Reorder WHERE product_id=@Id", c);
        q.Parameters.Add("@Id", SqlDbType.Int).Value = item.ProductId;
        ProductParameters(q, item);
        return q.ExecuteNonQuery() == 1;
    }

    public bool DeleteProduct(int id)
    {
        using var c = Open();
        using var t = c.BeginTransaction(IsolationLevel.Serializable);
        using var check = new SqlCommand("SELECT COUNT(*) FROM SALES_TRANSACTION_DETAIL WITH (UPDLOCK,HOLDLOCK) WHERE product_id=@Id", c, t);
        check.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
            throw new InvalidOperationException("This product has sales history and cannot be deleted.");

        using var q = new SqlCommand("DELETE FROM STORE_PRODUCT WHERE product_id=@Id", c, t);
        q.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        var deleted = q.ExecuteNonQuery() == 1;
        t.Commit();
        return deleted;
    }

    public int RecordSale(int productId, int quantity, string paymentMethod, int userId)
    {
        using var c = Open();
        using var t = c.BeginTransaction(IsolationLevel.Serializable);
        int unitId, stock;
        decimal price;

        using (var q = new SqlCommand("SELECT unit_id,unit_price,stock_quantity FROM STORE_PRODUCT WITH (UPDLOCK,HOLDLOCK) WHERE product_id=@Id", c, t))
        {
            q.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
            using var r = q.ExecuteReader();
            if (!r.Read()) throw new InvalidOperationException("Product not found.");
            unitId = N(r, "unit_id");
            price = D(r, "unit_price");
            stock = N(r, "stock_quantity");
        }

        if (quantity <= 0 || stock < quantity)
            throw new InvalidOperationException("The requested quantity is not available in stock.");

        var total = price * quantity;
        if (total > 99999999.99m)
            throw new InvalidOperationException("Sale total exceeds the database amount limit.");

        var saleId = NextId(c, t, "SALES_TRANSACTION", "sale_id");
        var detailId = NextId(c, t, "SALES_TRANSACTION_DETAIL", "sale_detail_id");

        using (var q = new SqlCommand("INSERT INTO SALES_TRANSACTION (sale_id,unit_id,recorded_by_user_id,sale_date,payment_method,total_amount) VALUES (@Id,@Unit,@User,CAST(GETDATE() AS DATE),@Method,@Total)", c, t))
        {
            q.Parameters.Add("@Id", SqlDbType.Int).Value = saleId;
            q.Parameters.Add("@Unit", SqlDbType.Int).Value = unitId;
            q.Parameters.Add("@User", SqlDbType.Int).Value = userId;
            q.Parameters.Add("@Method", SqlDbType.VarChar, 30).Value = paymentMethod;
            DecimalParameter(q, "@Total", total);
            q.ExecuteNonQuery();
        }

        using (var q = new SqlCommand("INSERT INTO SALES_TRANSACTION_DETAIL (sale_detail_id,sale_id,product_id,quantity,unit_price_at_sale,line_total) VALUES (@Detail,@Sale,@Product,@Quantity,@Price,@Total)", c, t))
        {
            q.Parameters.Add("@Detail", SqlDbType.Int).Value = detailId;
            q.Parameters.Add("@Sale", SqlDbType.Int).Value = saleId;
            q.Parameters.Add("@Product", SqlDbType.Int).Value = productId;
            q.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
            DecimalParameter(q, "@Price", price);
            DecimalParameter(q, "@Total", total);
            q.ExecuteNonQuery();
        }

        using (var q = new SqlCommand("UPDATE STORE_PRODUCT SET stock_quantity=stock_quantity-@Quantity WHERE product_id=@Id", c, t))
        {
            q.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
            q.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
            q.ExecuteNonQuery();
        }

        t.Commit();
        return saleId;
    }

    public bool AddPromotion(RetailPromotionRecord item, int userId)
    {
        using var c = Open();
        using var t = c.BeginTransaction(IsolationLevel.Serializable);
        using var q = new SqlCommand("INSERT INTO PROMOTION (promotion_id,unit_id,created_by_user_id,title,discount_type,discount_value,start_date,end_date,status) VALUES (@Id,@Unit,@User,@Title,@Type,@Value,@Start,@End,@Status)", c, t);
        q.Parameters.Add("@Id", SqlDbType.Int).Value = NextId(c, t, "PROMOTION", "promotion_id");
        PromotionParameters(q, item);
        q.Parameters.Add("@User", SqlDbType.Int).Value = userId;
        var saved = q.ExecuteNonQuery() == 1;
        t.Commit();
        return saved;
    }

    public bool UpdatePromotion(RetailPromotionRecord item)
    {
        using var c = Open();
        using var q = new SqlCommand("UPDATE PROMOTION SET unit_id=@Unit,title=@Title,discount_type=@Type,discount_value=@Value,start_date=@Start,end_date=@End,status=@Status WHERE promotion_id=@Id", c);
        q.Parameters.Add("@Id", SqlDbType.Int).Value = item.PromotionId;
        PromotionParameters(q, item);
        return q.ExecuteNonQuery() == 1;
    }

    public bool SetPromotionStatus(int id, string status)
    {
        using var c = Open();
        using var q = new SqlCommand("UPDATE PROMOTION SET status=@Status WHERE promotion_id=@Id", c);
        q.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        q.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = status;
        return q.ExecuteNonQuery() == 1;
    }

    private static int NextId(SqlConnection c, SqlTransaction t, string table, string column)
    {
        using var q = new SqlCommand($"SELECT ISNULL(MAX({column}),0)+1 FROM {table} WITH (UPDLOCK,HOLDLOCK)", c, t);
        return Convert.ToInt32(q.ExecuteScalar());
    }

    private static void ProductParameters(SqlCommand q, RetailProductRecord x)
    {
        q.Parameters.Add("@Unit", SqlDbType.Int).Value = x.UnitId;
        q.Parameters.Add("@Name", SqlDbType.VarChar, 100).Value = x.ProductName.Trim();
        q.Parameters.Add("@Sku", SqlDbType.VarChar, 30).Value = x.Sku.Trim();
        q.Parameters.Add("@Category", SqlDbType.VarChar, 50).Value = x.Category.Trim();
        DecimalParameter(q, "@Price", x.UnitPrice);
        q.Parameters.Add("@Stock", SqlDbType.Int).Value = x.StockQuantity;
        q.Parameters.Add("@Reorder", SqlDbType.Int).Value = x.ReorderLevel;
    }

    private static void PromotionParameters(SqlCommand q, RetailPromotionRecord x)
    {
        q.Parameters.Add("@Unit", SqlDbType.Int).Value = x.UnitId;
        q.Parameters.Add("@Title", SqlDbType.VarChar, 100).Value = x.Title.Trim();
        q.Parameters.Add("@Type", SqlDbType.VarChar, 20).Value = x.DiscountType;
        DecimalParameter(q, "@Value", x.DiscountValue);
        q.Parameters.Add("@Start", SqlDbType.Date).Value = x.StartDate.Date;
        q.Parameters.Add("@End", SqlDbType.Date).Value = x.EndDate.Date;
        q.Parameters.Add("@Status", SqlDbType.VarChar, 20).Value = x.Status;
    }

    private static void DecimalParameter(SqlCommand q, string name, decimal value)
    {
        var p = q.Parameters.Add(name, SqlDbType.Decimal);
        p.Precision = 10;
        p.Scale = 2;
        p.Value = value;
    }
}
