using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages;
public class SignInModel : PageModel{
    private readonly AuthenticationDatabase _database;
    private readonly PasswordHasher<UserItem> _hasher = new();
    private const string AdminRole = "Mall Administrator";
    private const string TenantRole = "Store Manager/Tenant";
    public SignInModel(AuthenticationDatabase database)
    {
        _database = database;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }
    public async Task<IActionResult> OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToPage();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var account = _database.GetUser(Input.Email);

        if (account == null)
        {
            ModelState.AddModelError(
                string.Empty, "Invalid email or password.");
            return Page();
        }

        var user = account.Value.User;
        var storedPassword = account.Value.PasswordHash;

        if (!string.Equals(user.Status?.Trim(), "Active",
            StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError(
                string.Empty,
                "Your account is inactive. Contact the administrator.");
            return Page();
        }

        var role = user.Role.Trim();

        bool isAdmin = string.Equals(role, AdminRole,
            StringComparison.OrdinalIgnoreCase);

        bool isTenant = string.Equals(role, TenantRole,
            StringComparison.OrdinalIgnoreCase);

        if (!isAdmin && !isTenant)
        {
            ModelState.AddModelError(
                string.Empty, "Your account role is not configured.");
            return Page();
        }

        var result = PasswordVerificationResult.Failed;

        if (!string.IsNullOrWhiteSpace(storedPassword))
        {
            try
            {
                result = _hasher.VerifyHashedPassword(
                    user, storedPassword, Input.Password);
            }
            catch (FormatException)
            {
                result = PasswordVerificationResult.Failed;
            }
        }

        if (result == PasswordVerificationResult.Failed &&
            string.Equals(storedPassword, Input.Password,
                StringComparison.Ordinal))
        {
            result = PasswordVerificationResult.SuccessRehashNeeded;
        }

        if (result == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(
                string.Empty, "Invalid email or password.");
            return Page();
        }

    
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            var newHash = _hasher.HashPassword(user, Input.Password);
            _database.UpdatePasswordHash(user.UserId, newHash);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, role)
        };

        var identity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        var principal = new ClaimsPrincipal(identity);

        var properties = new AuthenticationProperties
        {
            IsPersistent = Input.RememberMe,
            AllowRefresh = true
        };

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            properties);

        if (isAdmin)
            return RedirectToPage("/Index");

        if (isTenant)
            return RedirectToPage("/Tenant/Index");

        return Forbid();
    }

    public class LoginInput
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";

        public bool RememberMe { get; set; }
    }
}
