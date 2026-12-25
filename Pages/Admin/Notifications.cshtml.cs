using Mall_Mangement_System.Data;
using Mall_Mangement_System.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace Mall_Mangement_System.Pages.Admin;

[Authorize(Roles = "Mall Administrator")]
public class NotificationsModel : PageModel
{
    private readonly MallDatabase _database;

    public NotificationsModel(MallDatabase database) => _database = database;

    public List<AdminNotificationItem> Notifications { get; private set; } = new();

    public int UrgentCount => Notifications.Count(x => x.Severity == "Urgent");
    public int WarningCount => Notifications.Count(x => x.Severity == "Warning");
    public int SuccessCount => Notifications.Count(x => x.Severity == "Success");

    public void OnGet()
    {
        Notifications = _database.GetAdminNotifications();
    }
}
