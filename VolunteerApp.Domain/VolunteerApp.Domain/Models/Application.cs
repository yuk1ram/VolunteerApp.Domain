namespace VolunteerApp.Domain.Models;

/// <summary>Заявка на проект.</summary>
public class Application
{
    public int Id { get; set; }
    public int VolunteerId { get; set; }
    public Volunteer? Volunteer { get; set; }
    public int ProjectId { get; set; }
    public Project? Project { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime AppliedAt { get; set; } = DateTime.UtcNow;
}