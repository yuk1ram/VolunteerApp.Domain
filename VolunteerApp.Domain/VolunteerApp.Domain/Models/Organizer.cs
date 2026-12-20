namespace VolunteerApp.Domain.Models;

/// <summary>Организатор.</summary>
public class Organizer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
}