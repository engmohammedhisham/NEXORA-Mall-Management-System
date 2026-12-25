using System.ComponentModel.DataAnnotations;
using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Mall_Mangement_System.Pages.Admin;

public class PeopleModel : PageModel
{
    private readonly PeopleDatabase _database;
    private readonly PasswordHasher<UserItem> _hasher = new();

    public PeopleModel(PeopleDatabase database) => _database = database;

    public List<UserItem> Users { get; private set; } = new();
    public List<TechnicianItem> Technicians { get; private set; } = new();
    public bool ShowUserForm { get; private set; }
    public bool ShowTechnicianForm { get; private set; }
    public bool ShowEditUserForm { get; private set; }
    public bool ShowEditTechnicianForm { get; private set; }

    [BindProperty] public UserForm Input { get; set; } = new();
    [BindProperty] public TechnicianForm TechnicianInput { get; set; } = new();
    [BindProperty] public EditUserForm UserEditInput { get; set; } = new();
    [BindProperty] public EditTechnicianForm TechnicianEditInput { get; set; } = new();

    public void OnGet(int? editUserId, int? editTechnicianId)
    {
        LoadData();

        var user = Users.FirstOrDefault(x => x.UserId == editUserId);
        if (user != null)
        {
            UserEditInput = new EditUserForm
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                Phone = user.Phone,
                Status = user.Status
            };
            ShowEditUserForm = true;
        }

        var technician = Technicians.FirstOrDefault(x => x.TechnicianId == editTechnicianId);
        if (technician != null)
        {
            TechnicianEditInput = new EditTechnicianForm
            {
                TechnicianId = technician.TechnicianId,
                FullName = technician.FullName,
                Phone = technician.Phone,
                Specialization = technician.Specialization,
                Status = technician.Status
            };
            ShowEditTechnicianForm = true;
        }
    }

    public IActionResult OnPostAddUser()
    {
        ModelState.Clear();
        if (!TryValidateModel(Input, nameof(Input))) return ReturnPage(user: true);

        var user = new UserItem
        {
            FullName = Input.FullName.Trim(),
            Email = Input.Email.Trim(),
            Role = Input.Role,
            Phone = Input.Phone,
            Status = Input.Status
        };

        try
        {
            _database.AddUser(user, _hasher.HashPassword(user, Input.Password));
            TempData["SuccessMessage"] = "User added successfully.";
            return RedirectToPage();
        }
        catch (SqlException ex)
        {
            AddDatabaseError(ex, "Input.Email");
            return ReturnPage(user: true);
        }
    }

    public IActionResult OnPostAddTechnician()
    {
        ModelState.Clear();
        if (!TryValidateModel(TechnicianInput, nameof(TechnicianInput)))
            return ReturnPage(technician: true);

        var item = new TechnicianItem
        {
            FullName = TechnicianInput.FullName.Trim(),
            Phone = TechnicianInput.Phone,
            Specialization = TechnicianInput.Specialization,
            Status = TechnicianInput.Status
        };

        try
        {
            _database.AddTechnician(item);
            TempData["SuccessMessage"] = "Technician added successfully.";
            return RedirectToPage();
        }
        catch (SqlException ex)
        {
            AddDatabaseError(ex, "");
            return ReturnPage(technician: true);
        }
    }

    public IActionResult OnPostUpdateUser()
    {
        ModelState.Clear();
        if (!TryValidateModel(UserEditInput, nameof(UserEditInput)))
            return ReturnPage(editUser: true);

        var item = new UserItem
        {
            UserId = UserEditInput.UserId,
            FullName = UserEditInput.FullName.Trim(),
            Email = UserEditInput.Email.Trim(),
            Role = UserEditInput.Role,
            Phone = UserEditInput.Phone,
            Status = UserEditInput.Status
        };

        try
        {
            if (!_database.UpdateUser(item))
            {
                ModelState.AddModelError("", "User was not found.");
                return ReturnPage(editUser: true);
            }

            TempData["SuccessMessage"] = "User updated successfully.";
            return RedirectToPage();
        }
        catch (SqlException ex)
        {
            AddDatabaseError(ex, "UserEditInput.Email");
            return ReturnPage(editUser: true);
        }
    }

    public IActionResult OnPostUpdateTechnician()
    {
        ModelState.Clear();
        if (!TryValidateModel(TechnicianEditInput, nameof(TechnicianEditInput)))
            return ReturnPage(editTechnician: true);

        var item = new TechnicianItem
        {
            TechnicianId = TechnicianEditInput.TechnicianId,
            FullName = TechnicianEditInput.FullName.Trim(),
            Phone = TechnicianEditInput.Phone,
            Specialization = TechnicianEditInput.Specialization,
            Status = TechnicianEditInput.Status
        };

        try
        {
            if (!_database.UpdateTechnician(item))
            {
                ModelState.AddModelError("", "Technician was not found.");
                return ReturnPage(editTechnician: true);
            }

            TempData["SuccessMessage"] = "Technician updated successfully.";
            return RedirectToPage();
        }
        catch (SqlException ex)
        {
            AddDatabaseError(ex, "");
            return ReturnPage(editTechnician: true);
        }
    }

    private IActionResult ReturnPage(bool user = false, bool technician = false,
        bool editUser = false, bool editTechnician = false)
    {
        ShowUserForm = user;
        ShowTechnicianForm = technician;
        ShowEditUserForm = editUser;
        ShowEditTechnicianForm = editTechnician;
        LoadData();
        return Page();
    }

    private void LoadData()
    {
        Users = _database.GetUsers();
        Technicians = _database.GetTechnicians();
    }

    private void AddDatabaseError(SqlException ex, string field)
    {
        var message = ex.Number is 2601 or 2627
            ? "This value already exists."
            : $"Database error: {ex.Number}.";

        ModelState.AddModelError(field, message);
    }

    public class UserForm
    {
        [Required, StringLength(100)] public string FullName { get; set; } = "";
        [Required, EmailAddress, StringLength(120)] public string Email { get; set; } = "";
        [Required, MinLength(8)] public string Password { get; set; } = "";
        [Required, StringLength(30)] public string Role { get; set; } = "Store Manager/Tenant";
        [StringLength(20)] public string Phone { get; set; } = "";
        [Required] public string Status { get; set; } = "Active";
    }

    public class TechnicianForm
    {
        [Required, StringLength(100)] public string FullName { get; set; } = "";
        [StringLength(20)] public string Phone { get; set; } = "";
        [Required, StringLength(60)] public string Specialization { get; set; } = "";
        [Required] public string Status { get; set; } = "Active";
    }

    public class EditUserForm
    {
        [Range(1, int.MaxValue)] public int UserId { get; set; }
        [Required, StringLength(100)] public string FullName { get; set; } = "";
        [Required, EmailAddress, StringLength(120)] public string Email { get; set; } = "";
        [Required, StringLength(30)] public string Role { get; set; } = "";
        [StringLength(20)] public string Phone { get; set; } = "";
        [Required] public string Status { get; set; } = "Active";
    }

    public class EditTechnicianForm
    {
        [Range(1, int.MaxValue)] public int TechnicianId { get; set; }
        [Required, StringLength(100)] public string FullName { get; set; } = "";
        [StringLength(20)] public string Phone { get; set; } = "";
        [Required, StringLength(60)] public string Specialization { get; set; } = "";
        [Required] public string Status { get; set; } = "Active";
    }
}
