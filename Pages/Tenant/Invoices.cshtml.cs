using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages.Tenant;
[Authorize(Roles = "Store Manager/Tenant")]
public class InvoicesModel : PageModel{
    private readonly MallDatabase _db;
    public InvoicesModel(MallDatabase db) => _db = db;
    public List<InvoiceItem> Invoices { get; private set; } = new();
    public List<PaymentItem> Payments { get; private set; } = new();
    public decimal TotalBilled => Invoices.Sum(x => x.TotalAmount);
    public int PaidInvoices => Invoices.Count(x =>
        x.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase));
    public IActionResult OnGet(){
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id)|| id <= 0)
            return Forbid();
        Invoices = _db.GetTenantInvoices(id);
        Payments = _db.GetTenantPayments(id);
        return Page();
    }
}
