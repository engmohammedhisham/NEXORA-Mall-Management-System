using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Pages.Tenant;
[Authorize(Roles = "Store Manager/Tenant")]
public class ProfileModel : TenantPageModel
{
    private readonly MallDatabase _db;

    public ProfileModel(MallDatabase db) => _db = db;

    public UserItem Profile { get; private set; } = new();

    [BindProperty]
    public ProfileInput Input { get; set; } = new();

    [TempData]
    public string? SuccessMessage { get; set; }

    public IActionResult OnGet()
    {
        if (!TryGetTenantUserId(out int id)) return Forbid();
        if (!LoadProfile(id, true)) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!TryGetTenantUserId(out int id)) return Forbid();

        Input.FullName = Input.FullName?.Trim() ?? "";
        Input.Email = Input.Email?.Trim() ?? "";
        Input.Phone = Input.Phone?.Trim() ?? "";

        if (!ModelState.IsValid)
        {
            if (!LoadProfile(id)) return NotFound();
            return Page();
        }

        try
        {
            bool saved = _db.UpdateTenantProfile(id, new UserItem
            {
                FullName = Input.FullName,
                Email = Input.Email,
                Phone = Input.Phone
            });

            if (!saved) return NotFound();

            await RefreshCookieAsync();
            SuccessMessage = "Profile updated successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("Input.Email", ex.Message);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            ModelState.AddModelError("Input.Email", "Email already exists.");
        }
        catch (SqlException)
        {
            ModelState.AddModelError("", "Unable to save profile.");
        }

        if (!LoadProfile(id)) return NotFound();
        return Page();
    }

    private bool LoadProfile(int id, bool populate = false)
    {
        Profile = _db.GetTenantProfile(id);
        if (Profile.UserId <= 0) return false;

        if (populate)
        {
            Input.FullName = Profile.FullName;
            Input.Email = Profile.Email;
            Input.Phone = Profile.Phone;
        }

        return true;
    }

    private async Task RefreshCookieAsync()
    {
        var result = await HttpContext.AuthenticateAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        var claims = User.Claims
            .Where(x => x.Type != ClaimTypes.Name && x.Type != ClaimTypes.Email)
            .ToList();

        claims.Add(new Claim(ClaimTypes.Name, Input.FullName));
        claims.Add(new Claim(ClaimTypes.Email, Input.Email));

        var identity = new ClaimsIdentity(
            claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            result.Properties ?? new AuthenticationProperties
            {
                IsPersistent = true,
                AllowRefresh = true
            });
    }

    public class ProfileInput
    {
        [Required, StringLength(100, MinimumLength = 2)]
        public string FullName { get; set; } = "";

        [Required, EmailAddress, StringLength(120)]
        public string Email { get; set; } = "";

        [Phone, StringLength(20)]
        public string Phone { get; set; } = "";
    }
}
