using System.ComponentModel.DataAnnotations;

namespace VolunteerApp.Domain.Models;

/// <summary>Волонтёрский проект.</summary>
public class Project
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название проекта")]
    [StringLength(200)]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string Description { get; set; } = "";

    /// <summary>Категория работ (Экология, Социальная помощь и т.д.).</summary>
    public string Category { get; set; } = "Другое";

    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(7);

    public string Location { get; set; } = "";

    [Range(1, 1000, ErrorMessage = "Количество участников от 1 до 1000")]
    public int MaxParticipants { get; set; } = 10;

    /// <summary>Статус: Planned / Active / Completed.</summary>
    public string Status { get; set; } = "Planned";
}