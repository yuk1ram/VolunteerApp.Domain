using Microsoft.AspNetCore.Mvc;
using VolunteerApp.Data;
using VolunteerApp.Domain.Models;

namespace VolunteerApp.Web.Controllers;

/// <summary>Проекты.</summary>
public class ProjectsController : Controller
{
    private readonly AppDbContext _db;
    public ProjectsController(AppDbContext db) => _db = db;

    /// <summary>Список всех проектов.</summary>
    public IActionResult Index()
        => View(_db.Projects.OrderByDescending(p => p.Id).ToList());

    /// <summary>Форма создания нового проекта.</summary>
    public IActionResult Create()
        => View(new Project
        {
            StartDate = DateTime.Today,
            EndDate = DateTime.Today.AddDays(7),
            MaxParticipants = 10,
            Status = "Planned",
            Category = "Экология"
        });

    /// <summary>Сохранение проекта с проверкой дат и названия.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Project p)
    {
        if (p.EndDate < p.StartDate)
            ModelState.AddModelError(nameof(p.EndDate), "Дата окончания не может быть раньше даты начала");

        if (string.IsNullOrWhiteSpace(p.Title))
            ModelState.AddModelError(nameof(p.Title), "Введите название проекта");

        if (!ModelState.IsValid)
            return View(p);

        _db.Projects.Add(p);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}