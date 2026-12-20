using System.ComponentModel.DataAnnotations;

namespace VolunteerApp.Domain.Models;

/// <summary>Волонтёр.</summary>
public class Volunteer
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Range(14, 100)]
    public int Age { get; set; }

    public string Skills { get; set; } = "";
}