using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Mall_Mangement_System.Pages.Tenant;

public abstract class TenantPageModel : PageModel
{
    protected bool TryGetTenantUserId(out int tenantUserId)
    {
        return int.TryParse(
            User.FindFirstValue(ClaimTypes.NameIdentifier),
            out tenantUserId) && tenantUserId > 0;
    }
}
