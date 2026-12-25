
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Mall_Mangement_System.Pages.Admin;

public class MallUnitsModel : PageModel
{
    private readonly MallUnitsDatabase _database;

    public MallUnitsModel(MallUnitsDatabase database)
    {
        _database = database;
    }

    public List<FloorItem> Floors { get; private set; } = new();
    public List<UnitItem> Units { get; private set; } = new();
    public bool ShowFloorForm { get; private set; }
    public bool ShowUnitForm { get; private set; }

    [BindProperty]
    public FloorItem FloorInput { get; set; } = new();

    [BindProperty]
    public UnitItem UnitInput { get; set; } = new();

    public void OnGet(int? editFloorId, int? editUnitId)
    {
        LoadData();

        var floor = Floors.FirstOrDefault(x => x.FloorId == editFloorId);
        if (floor != null)
        {
            FloorInput = floor;
            ShowFloorForm = true;
        }

        var unit = Units.FirstOrDefault(x => x.UnitId == editUnitId);
        if (unit != null)
        {
            UnitInput = unit;
            ShowUnitForm = true;
        }
    }

    public IActionResult OnPostAddFloor() => SaveFloor(false);
    public IActionResult OnPostUpdateFloor() => SaveFloor(true);
    public IActionResult OnPostAddUnit() => SaveUnit(false);
    public IActionResult OnPostUpdateUnit() => SaveUnit(true);

    public IActionResult OnPostDeleteFloor(int floorId)
    {
        try
        {
            var deleted = _database.DeleteFloor(floorId);
            TempData[deleted ? "SuccessMessage" : "ErrorMessage"] =
                deleted ? "Floor deleted." : "Floor contains units or does not exist.";
        }
        catch (SqlException)
        {
            TempData["ErrorMessage"] = "Floor could not be deleted.";
        }

        return RedirectToPage();
    }

    public IActionResult OnPostDeleteUnit(int unitId)
    {
        try
        {
            var deleted = _database.DeleteUnit(unitId);
            TempData[deleted ? "SuccessMessage" : "ErrorMessage"] =
                deleted ? "Unit deleted." : "Unit is linked to other records or does not exist.";
        }
        catch (SqlException)
        {
            TempData["ErrorMessage"] = "Unit could not be deleted.";
        }

        return RedirectToPage();
    }

    private IActionResult SaveFloor(bool update)
    {
        if (string.IsNullOrWhiteSpace(FloorInput.FloorName) ||
            FloorInput.FloorName.Trim().Length > 50)
            ModelState.AddModelError("FloorInput.FloorName", "Enter a floor name up to 50 characters.");

        if (FloorInput.FloorNumber < -10 || FloorInput.FloorNumber > 100)
            ModelState.AddModelError("FloorInput.FloorNumber", "Invalid floor number.");

        if (FloorInput.Zone?.Length > 50)
            ModelState.AddModelError("FloorInput.Zone", "Zone must be 50 characters or less.");

        if (!ModelState.IsValid)
        {
            ShowFloorForm = true;
            LoadData();
            return Page();
        }

        try
        {
            var saved = update
                ? _database.UpdateFloor(FloorInput)
                : _database.AddFloor(FloorInput);

            TempData[saved ? "SuccessMessage" : "ErrorMessage"] =
                saved ? "Floor saved successfully." : "Floor could not be saved.";

            return RedirectToPage();
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, $"Database error: {ex.Number}");
            ShowFloorForm = true;
            LoadData();
            return Page();
        }
    }

    private IActionResult SaveUnit(bool update)
    {
        LoadData();

        if (!Floors.Any(x => x.FloorId == UnitInput.FloorId))
            ModelState.AddModelError("UnitInput.FloorId", "Select a valid floor.");

        if (string.IsNullOrWhiteSpace(UnitInput.UnitNumber) ||
            UnitInput.UnitNumber.Trim().Length > 15)
            ModelState.AddModelError("UnitInput.UnitNumber", "Invalid unit number.");

        if (string.IsNullOrWhiteSpace(UnitInput.UnitType) ||
            UnitInput.UnitType.Trim().Length > 50)
            ModelState.AddModelError("UnitInput.UnitType", "Invalid unit type.");

        if (UnitInput.AreaSqm < 0.01m || UnitInput.AreaSqm > 999999.99m)
            ModelState.AddModelError("UnitInput.AreaSqm", "Invalid area.");

        if (UnitInput.BaseRent < 0 || UnitInput.BaseRent > 99999999.99m)
            ModelState.AddModelError("UnitInput.BaseRent", "Invalid rent.");

        if (!new[] { "Available", "Reserved", "Occupied" }.Contains(UnitInput.Status))
            ModelState.AddModelError("UnitInput.Status", "Select a valid status.");

        if (!ModelState.IsValid)
        {
            ShowUnitForm = true;
            return Page();
        }

        try
        {
            var saved = update
                ? _database.UpdateUnit(UnitInput.FloorId, UnitInput)
                : _database.AddUnit(UnitInput.FloorId, UnitInput);

            TempData[saved ? "SuccessMessage" : "ErrorMessage"] =
                saved ? "Unit saved successfully." : "Unit could not be saved.";

            return RedirectToPage();
        }
        catch (SqlException ex)
        {
            ModelState.AddModelError(string.Empty, $"Database error: {ex.Number}");
            ShowUnitForm = true;
            LoadData();
            return Page();
        }
    }

    private void LoadData()
    {
        Floors = _database.GetFloors();
        Units = _database.GetUnits();
    }
}
