using Microsoft.AspNetCore.Mvc;
using VolunteerApp.Data;
using VolunteerApp.Domain.Models;

namespace VolunteerApp.Web.Controllers;

/// <summary>Контроллер для управления волонтёрскими проектами.</summary>
public class ProjectsController : Controller
{
    private readonly AppDbContext _db;

    /// <summary>Конструктор контроллера.</summary>
    /// <param name="db">Контекст базы данных.</param>
    public ProjectsController(AppDbContext db)
    {
        _db = db;
    }

    /// <summary>Список всех проектов.</summary>
    public IActionResult Index()
    {
        var projects = _db.Projects
            .OrderByDescending(p => p.Id)
            .ToList();
        return View(projects);
    }

    /// <summary>Форма создания нового проекта (GET).</summary>
    public IActionResult Create()
    {
        // Значения по умолчанию для формы
        var model = new Project
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
            MaxParticipants = 10,
            Category = "Экология",
            Status = "Planned"
        };
        return View(model);
    }

    /// <summary>Сохранение нового проекта (POST).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Project project)
    {
        // Проверка дат
        if (project.EndDate < project.StartDate)
        {
            ModelState.AddModelError(nameof(Project.EndDate),
                "Дата окончания не может быть раньше даты начала.");
        }

        // Проверка названия
        if (string.IsNullOrWhiteSpace(project.Title))
        {
            ModelState.AddModelError(nameof(Project.Title),
                "Введите название проекта.");
        }

        if (!ModelState.IsValid)
        {
            return View(project);
        }

        _db.Projects.Add(project);
        _db.SaveChanges();

        return RedirectToAction(nameof(Index));
    }
}