namespace Mall_Mangement_System.Models;
public class AdminNotificationItem
{
    public string Key { get; set; } = "";

    public string Category { get; set; } = "";

    public string Title { get; set; } = "";

    public string Message { get; set; } = "";

    public DateTime OccurredAt { get; set; }

    public string Severity { get; set; } = "";

    public string Reference { get; set; } = "";

    public string TargetPage { get; set; } = "/Notifications";
}