using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Pages.Tenant;

[Authorize(Roles = "Store Manager/Tenant")]
public class MaintenanceModel : PageModel
{
    private readonly MallDatabase _db;

    public MaintenanceModel(MallDatabase db) => _db = db;

    private int UserId => int.TryParse(
        User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public List<UnitItem> Units { get; private set; } = new();
    public List<TicketItem> Tickets { get; private set; } = new();
    public List<TicketItem> Requests => Tickets;
    public List<MaintenanceUpdateItem> Updates { get; private set; } = new();

    [BindProperty]
    public RequestInput Input { get; set; } = new();

    public RequestInput NewRequest
    {
        get => Input;
        set => Input = value;
    }

    [TempData] public string? StoreMessage { get; set; }
    [TempData] public string? StoreError { get; set; }

    public IActionResult OnGet() => LoadPage();

    public IActionResult OnPostSubmit()
    {
        if (UserId <= 0) return Forbid();

        if (!ModelState.IsValid)
        {
            StoreError = "Please complete all fields correctly.";
            return LoadPage();
        }

        try
        {
            _db.AddTenantMaintenanceTicket(
                UserId, Input.UnitId, Input.Title,
                Input.Description, Input.Priority);

            StoreMessage = "Maintenance request submitted successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            StoreError = ex.Message;
        }
        catch (SqlException)
        {
            StoreError = "Unable to save the request.";
        }

        return LoadPage();
    }

    private IActionResult LoadPage()
    {
        if (UserId <= 0) return Forbid();

        Units = _db.GetTenantStoreUnits(UserId);
        Tickets = _db.GetTenantMaintenanceRequests(UserId);
        Updates = _db.GetTenantMaintenanceUpdates(UserId);

        if (Input.UnitId == 0 && Units.Count > 0)
            Input.UnitId = Units[0].UnitId;

        return Page();
    }

    public class RequestInput
    {
        [Range(1, int.MaxValue)]
        public int UnitId { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; } = "";

        [Required, StringLength(2000)]
        public string Description { get; set; } = "";

        [RegularExpression("^(Low|Medium|High)$")]
        public string Priority { get; set; } = "Medium";
    }
}
