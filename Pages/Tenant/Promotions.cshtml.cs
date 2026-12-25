using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Pages.Tenant;
[Authorize(Roles = "Store Manager/Tenant")]
public class PromotionsModel : PageModel{
    private readonly TenantPromotionsDatabase _database;

    public PromotionsModel(IConfiguration configuration)
    {
        _database = new TenantPromotionsDatabase(configuration);
    }

    public List<UnitItem> Units { get; private set; } = new();
    public List<PromotionItem> Promotions { get; private set; } = new();

    [BindProperty]
    public PromotionInput NewPromotion { get; set; } = new();

    [TempData]
    public string? StoreMessage { get; set; }

    [TempData]
    public string? StoreError { get; set; }

    public IActionResult OnGet()
    {
        int userId = GetUserId();

        if (userId <= 0)
        {
            return Forbid();
        }

        LoadData(userId);
        return Page();
    }

    public IActionResult OnPostAdd()
    {
        int userId = GetUserId();

        if (userId <= 0)
        {
            return Forbid();
        }

        try
        {
            _database.AddPromotion(
                userId,
                NewPromotion.UnitId,
                NewPromotion.Title,
                NewPromotion.DiscountType,
                NewPromotion.DiscountValue,
                NewPromotion.StartDate,
                NewPromotion.EndDate);

            StoreMessage = "Promotion added successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            StoreError = ex.Message;
        }
        catch (SqlException)
        {
            StoreError = "SQL Server could not save the promotion.";
        }

        LoadData(userId);
        return Page();
    }

    public IActionResult OnPostUpdate(
        int promotionId,
        string title,
        string discountType,
        decimal discountValue,
        DateTime startDate,
        DateTime endDate)
    {
        int userId = GetUserId();

        if (userId <= 0)
        {
            return Forbid();
        }

        try
        {
            _database.UpdatePromotion(
                userId, promotionId, title,
                discountType, discountValue, startDate, endDate);

            StoreMessage = "Promotion updated successfully.";
        }
        catch (InvalidOperationException ex)
        {
            StoreError = ex.Message;
        }
        catch (SqlException)
        {
            StoreError = "SQL Server could not update the promotion.";
        }

        return RedirectToPage();
    }

    public IActionResult OnPostDelete(int promotionId)
    {
        int userId = GetUserId();

        if (userId <= 0)
        {
            return Forbid();
        }

        try
        {
            _database.DeletePromotion(userId, promotionId);
            StoreMessage = "Promotion deleted successfully.";
        }
        catch (InvalidOperationException ex)
        {
            StoreError = ex.Message;
        }
        catch (SqlException)
        {
            StoreError = "SQL Server could not delete the promotion.";
        }

        return RedirectToPage();
    }

    private int GetUserId()
    {
        if (int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id))
        {
            return id;
        }
        else
        {
            return 0;
        }
    }

    private void LoadData(int userId)
    {
        Units = _database.GetTenantUnits(userId);
        Promotions = _database.GetTenantPromotions(userId);

        if (NewPromotion.UnitId <= 0 && Units.Count > 0)
        {
            NewPromotion.UnitId = Units[0].UnitId;
        }
    }

    public class PromotionInput
    {
        public int UnitId { get; set; }
        public string Title { get; set; } = "";
        public string DiscountType { get; set; } = "Percentage";
        public decimal DiscountValue { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7);
    }
}