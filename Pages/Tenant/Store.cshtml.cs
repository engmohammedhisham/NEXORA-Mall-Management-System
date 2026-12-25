using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages.Tenant;
[Authorize(Roles = "Store Manager/Tenant")]
public class StoreModel : PageModel
{
    private readonly MallDatabase _database;

    public StoreModel(MallDatabase database)
    {
        _database = database;
    }

    public List<ProductItem> Products { get; private set; } = new();
    public List<UnitItem> Units { get; private set; } = new();

    [BindProperty]
    public NewProductInput NewProduct { get; set; } = new();

    [TempData]
    public string? StoreMessage { get; set; }

    [TempData]
    public string? StoreError { get; set; }

    public IActionResult OnGet()
    {
        var tenantUserId = GetTenantUserId();

        if (tenantUserId <= 0)
            return Forbid();

        LoadPageData(tenantUserId);
        return Page();
    }

    public IActionResult OnPostAddProduct()
    {
        var tenantUserId = GetTenantUserId();

        if (tenantUserId <= 0)
            return Forbid();

        if (NewProduct.UnitId <= 0 ||
            string.IsNullOrWhiteSpace(NewProduct.ProductName) ||
            string.IsNullOrWhiteSpace(NewProduct.Sku) ||
            string.IsNullOrWhiteSpace(NewProduct.Category) ||
            NewProduct.UnitPrice <= 0)
        {
            StoreError = "Complete all product fields and enter a valid price.";
            LoadPageData(tenantUserId);
            return Page();
        }

        try
        {
            _database.AddTenantProduct(
                tenantUserId,
                NewProduct.UnitId,
                NewProduct.ProductName,
                NewProduct.Sku,
                NewProduct.Category,
                NewProduct.UnitPrice);

            StoreMessage = "Product added successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            StoreError = ex.Message;
            LoadPageData(tenantUserId);
            return Page();
        }
    }

    public IActionResult OnPostUpdateProduct(
        int productId,
        string productName,
        string sku,
        string category,
        decimal unitPrice)
    {
        var tenantUserId = GetTenantUserId();

        if (tenantUserId <= 0)
            return Forbid();

        try
        {
            _database.UpdateTenantProduct(
                tenantUserId,
                productId,
                productName,
                sku,
                category,
                unitPrice);

            StoreMessage = "Product updated successfully.";
        }
        catch (InvalidOperationException ex)
        {
            StoreError = ex.Message;
        }

        return RedirectToPage();
    }

    public IActionResult OnPostDeleteProduct(int productId)
    {
        var tenantUserId = GetTenantUserId();

        if (tenantUserId <= 0)
            return Forbid();

        try
        {
            _database.DeleteTenantProduct(tenantUserId, productId);
            StoreMessage = "Product deleted successfully.";
        }
        catch (InvalidOperationException ex)
        {
            StoreError = ex.Message;
        }

        return RedirectToPage();
    }

    private int GetTenantUserId()
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out var userId) ? userId : 0;
    }

    private void LoadPageData(int tenantUserId)
    {
        Units = _database.GetTenantStoreUnits(tenantUserId);
        Products = _database.GetTenantProducts(tenantUserId);

        if (NewProduct.UnitId <= 0 && Units.Count > 0)
            NewProduct.UnitId = Units[0].UnitId;
    }

    public class NewProductInput
    {
        public int UnitId { get; set; }
        public string ProductName { get; set; } = "";
        public string Sku { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal UnitPrice { get; set; }
    }
}
