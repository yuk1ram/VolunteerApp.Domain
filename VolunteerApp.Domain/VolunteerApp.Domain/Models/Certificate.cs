namespace VolunteerApp.Domain.Models;

/// <summary>Сертификат.</summary>
public class Certificate
{
    public int Id { get; set; }
    public int VolunteerId { get; set; }
    public Volunteer? Volunteer { get; set; }
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public string FilePath { get; set; } = "";
}