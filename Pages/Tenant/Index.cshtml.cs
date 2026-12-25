using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mall_Mangement_System.Pages.Tenant;

[Authorize(Roles = "Store Manager/Tenant")]
public class IndexModel : PageModel
{
    private readonly MallDatabase _database;

    public IndexModel(MallDatabase database)
    {
        _database = database;
    }

    public LeaseItem Lease { get; private set; } = new();

    public InvoiceItem LatestInvoice { get; private set; } = new();

    public List<TicketItem> Tickets { get; private set; } = new();

    public int ProductCount { get; private set; }

    public bool HasLease => Lease.LeaseId > 0;

    public bool HasInvoice => LatestInvoice.InvoiceId > 0;

    public IActionResult OnGet()
    {
        var userIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        if (!int.TryParse(userIdValue, out int tenantUserId)
            || tenantUserId <= 0)
        {
            return Forbid();
        }

        Lease = _database.GetTenantLease(tenantUserId)
                ?? new LeaseItem();

        LatestInvoice = _database
            .GetTenantInvoices(tenantUserId)
            .FirstOrDefault() ?? new InvoiceItem();

        Tickets = _database.GetTenantTickets(tenantUserId)
                ?? new List<TicketItem>();

        ProductCount = _database
            .GetTenantProducts(tenantUserId)
            .Count;

        return Page();
    }
}
