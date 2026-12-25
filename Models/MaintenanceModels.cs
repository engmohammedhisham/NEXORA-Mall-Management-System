namespace Mall_Mangement_System.Models;
public class MaintenanceRequestItem
{
    public int TicketId { get; set; }
    public int UnitId { get; set; }
    public string UnitNumber { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Priority { get; set; } = "";
    public string Status { get; set; } = "";
    public string TechnicianName { get; set; } = "";
    public string CreatedAt { get; set; } = "";
}

public class MaintenanceUpdateItem
{
    public int TicketId { get; set; }
    public string UpdatedBy { get; set; } = "";
    public string Status { get; set; } = "";
    public string UpdateNote { get; set; } = "";
    public string UpdatedAt { get; set; } = "";
}
