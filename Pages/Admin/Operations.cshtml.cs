using System.Security.Claims;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Pages.Admin;
[Authorize(Roles = "Mall Administrator")]
public class OperationsModel : PageModel
{
    private readonly MallDatabase _database;
    private readonly OperationsDatabase _operations;

    public OperationsModel(MallDatabase database, OperationsDatabase operations)
    {
        _database = database;
        _operations = operations;
    }

    public List<TicketItem> Tickets { get; private set; } = new();
    public List<UtilityReadingItem> UtilityReadings { get; private set; } = new();
    public List<TechnicianItem> Technicians { get; private set; } = new();
    public List<UserItem> Tenants { get; private set; } = new();
    public List<UnitItem> Units { get; private set; } = new();
    public int UpdateCount { get; private set; }
    public string OpenPanel { get; private set; } = "";

    [BindProperty]
    public TicketInput Ticket { get; set; } = new();

    [BindProperty]
    public AssignInput Assignment { get; set; } = new();

    [BindProperty]
    public StatusInput StatusUpdate { get; set; } = new();

    public void OnGet()
    {
        LoadData();
    }

    public IActionResult OnPostCreateTicket()
    {
        try
        {
            _operations.CreateTicket(Ticket.UnitId, Ticket.TenantId,
                Ticket.Title, Ticket.Description, Ticket.Priority, CurrentUserId());

            TempData["SuccessMessage"] = "Maintenance ticket created successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            return ShowError("ticket", ex.Message);
        }
        catch (SqlException)
        {
            return ShowError("ticket", "Database error while creating ticket.");
        }
    }

    public IActionResult OnPostAssignTechnician()
    {
        try
        {
            _operations.AssignTechnician(Assignment.TicketId,
                Assignment.TechnicianId, CurrentUserId(), Assignment.Note);

            TempData["SuccessMessage"] = "Technician assigned successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            return ShowError("assignment", ex.Message);
        }
        catch (SqlException)
        {
            return ShowError("assignment", "Database error while assigning technician.");
        }
    }

    public IActionResult OnPostUpdateStatus()
    {
        try
        {
            _operations.UpdateTicketStatus(StatusUpdate.TicketId,
                StatusUpdate.Status, StatusUpdate.Note, CurrentUserId());

            TempData["SuccessMessage"] = "Ticket status updated successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            return ShowError("status", ex.Message);
        }
        catch (SqlException)
        {
            return ShowError("status", "Database error while updating ticket.");
        }
    }

    private int CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(value, out int id))
            throw new InvalidOperationException("Please sign in again.");

        return id;
    }

    private IActionResult ShowError(string panel, string message)
    {
        OpenPanel = panel;
        ModelState.AddModelError(string.Empty, message);
        LoadData();
        return Page();
    }

    private void LoadData()
    {
        Tickets = _database.GetTickets();
        UtilityReadings = _database.GetUtilityReadings();

        Technicians = _database.GetTechnicians()
            .Where(x => x.Status == "Active").ToList();

        Tenants = _database.GetUsers()
            .Where(x => x.Role == "Store Manager/Tenant" && x.Status == "Active")
            .ToList();

        Units = _database.GetUnits();
        UpdateCount = _database.GetDashboardCounts().MaintenanceUpdateCount;
    }

    public class TicketInput
    {
        public int UnitId { get; set; }
        public int TenantId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Priority { get; set; } = "Medium";
    }

    public class AssignInput
    {
        public int TicketId { get; set; }
        public int TechnicianId { get; set; }
        public string Note { get; set; } = "";
    }

    public class StatusInput
    {
        public int TicketId { get; set; }
        public string Status { get; set; } = "Open";
        public string Note { get; set; } = "";
    }
}
