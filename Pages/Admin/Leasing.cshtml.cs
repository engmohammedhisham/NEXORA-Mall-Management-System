using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Pages.Admin;
public class LeasingModel : PageModel{
    private readonly LeasingDatabase _database;
    public LeasingModel(LeasingDatabase database) => _database = database;
    public List<LeaseItem> Leases { get; private set; } = new();
    public List<LeaseTenantOption> Tenants { get; private set; } = new();
    public List<LeaseUnitOption> Units { get; private set; } = new();
    public bool ShowForm { get; private set; }

    [BindProperty]
    public bool IsRenewal { get; set; }

    [BindProperty]
    public LeaseFormData LeaseInput { get; set; } = new();

    public void OnGet(int? editLeaseId, int? renewLeaseId)
    {
        Leases = _database.GetLeases();

        if (renewLeaseId.HasValue)
        {
            var old = _database.GetLease(renewLeaseId.Value);

            if (old == null ||(old.Status != "Active" && old.Status != "Pending") ||old.EndDate.Date < DateTime.Today)
            {
                TempData["ErrorMessage"] = "This contract cannot be renewed. Create a new contract instead.";
            }
            else
            {
                LeaseInput = old;
                LeaseInput.EndDate = old.EndDate.Date.AddYears(1);
                LeaseInput.Status = old.StartDate.Date > DateTime.Today ? "Pending" : "Active";
                IsRenewal = true;
                ShowForm = true;
            }
        }
        else if (editLeaseId.HasValue)
        {
            LeaseInput = _database.GetLease(editLeaseId.Value) ?? new LeaseFormData();
            ShowForm = LeaseInput.LeaseId > 0;
        }

        LoadOptions();
    }

    public IActionResult OnPostAddLease() => Save(false);

    public IActionResult OnPostUpdateLease() => Save(true);

    public IActionResult OnPostTerminateLease(int id)
    {
        try
        {
            var lease = _database.GetLease(id);
            if (lease == null ||
                (lease.Status != "Active" && lease.Status != "Pending"))
                throw new InvalidOperationException("Active contract not found.");

            lease.Status = "Terminated";
            _database.UpdateLease(lease);

            TempData["SuccessMessage"] = "Contract terminated and unit availability refreshed.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (SqlException)
        {
            TempData["ErrorMessage"] = "The contract could not be terminated.";
        }
        return RedirectToPage();
    }
    private IActionResult Save(bool update)
    {
        ModelState.Clear();

        if (LeaseInput.TenantUserId <= 0 || LeaseInput.UnitId <= 0)
            ModelState.AddModelError("", "Select a tenant and commercial unit.");

        if (LeaseInput.EndDate.Date <= LeaseInput.StartDate.Date)
            ModelState.AddModelError("", "End date must be after start date.");

        if (LeaseInput.MonthlyRent <= 0 || LeaseInput.MonthlyRent > 99999999.99m)
            ModelState.AddModelError("", "Enter a valid monthly rent.");

        if (LeaseInput.DepositAmount < 0 || LeaseInput.DepositAmount > 99999999.99m)
            ModelState.AddModelError("", "Enter a valid deposit amount.");

        if (!new[] { "Active", "Pending", "Expired", "Terminated" }.Contains(LeaseInput.Status))
            ModelState.AddModelError("", "Select a valid contract status.");

        if (!update && LeaseInput.Status == "Terminated")
            ModelState.AddModelError("", "A new contract cannot start as terminated.");

        if (!ModelState.IsValid)
            return ReturnPage();

        try
        {
            if (update)
                _database.UpdateLease(LeaseInput);
            else
                _database.AddLease(LeaseInput);

            TempData["SuccessMessage"] = IsRenewal
                ? "Contract renewed successfully."
                : update ? "Contract updated successfully." : "Contract created successfully.";

            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            return ReturnPage();
        }
        catch (SqlException)
        {
            ModelState.AddModelError("", "Database operation failed. Check the contract information.");
            return ReturnPage();
        }
    }
    private IActionResult ReturnPage()
    {
        ShowForm = true;
        Leases = _database.GetLeases();
        LoadOptions();
        return Page();
    }
    private void LoadOptions()
    {
        Tenants = _database.GetTenants(
            LeaseInput.TenantUserId > 0 ? LeaseInput.TenantUserId : null);

        Units = _database.GetUnits(
            LeaseInput.UnitId > 0 ? LeaseInput.UnitId : null);
    }
}