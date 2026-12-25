using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages.Tenant;
[Authorize(Roles = "Store Manager/Tenant")]
public class LeaseModel : PageModel
{
    private readonly MallDatabase _db;
    public LeaseModel(MallDatabase db) => _db = db;
    public List<LeaseItem> Leases { get; private set; } = new();
    public int ActiveCount => Leases.Count(x =>
        x.Status.Equals("Active", StringComparison.OrdinalIgnoreCase));
    public decimal MonthlyRent => Leases
        .Where(x => x.Status.Equals("Active", StringComparison.OrdinalIgnoreCase))
        .Sum(x => x.MonthlyRent);
    public IActionResult OnGet()
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id)|| id <= 0)
            return Forbid();
        Leases = _db.GetTenantLeases(id);
        return Page();
    }
}
