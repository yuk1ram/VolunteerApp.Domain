using System.ComponentModel.DataAnnotations;

namespace VolunteerApp.Domain.Models;

/// <summary>Пользователь системы.</summary>
public class User
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    public string Role { get; set; } = "Volunteer";
}