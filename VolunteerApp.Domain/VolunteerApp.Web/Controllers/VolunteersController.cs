using Microsoft.AspNetCore.Mvc;
using VolunteerApp.Data;
using VolunteerApp.Domain.Models;

namespace VolunteerApp.Web.Controllers;

/// <summary>Волонтёры.</summary>
public class VolunteersController : Controller
{
    private readonly AppDbContext _db;
    public VolunteersController(AppDbContext db) => _db = db;

    public IActionResult Index() => View(_db.Volunteers.ToList());

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Volunteer v)
    {
        if (!ModelState.IsValid) return View(v);
        _db.Volunteers.Add(v);
        _db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
}