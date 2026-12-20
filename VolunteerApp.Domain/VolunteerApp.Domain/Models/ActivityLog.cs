namespace VolunteerApp.Domain.Models;

/// <summary>Отработанные часы.</summary>
public class ActivityLog
{
    public int Id { get; set; }
    public int VolunteerId { get; set; }
    public Volunteer? Volunteer { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public decimal Hours { get; set; }
    public string Description { get; set; } = "";
    public string Status { get; set; } = "Approved";
}