using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages;

[Authorize]
public class LogoutModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string CancelPage { get; set; } = "/";

    public void OnGet()
    {
        if (!Url.IsLocalUrl(CancelPage) || CancelPage == "/")
            CancelPage = User.IsInRole("Mall Administrator")
                ? "/Admin/Index"
                : User.IsInRole("Store Manager/Tenant")
                    ? "/Tenant"
                    : "/";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Redirect("/");
    }
}
