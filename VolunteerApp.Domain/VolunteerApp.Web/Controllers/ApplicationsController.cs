using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VolunteerApp.Data;
using VolunteerApp.Domain.Services;

namespace VolunteerApp.Web.Controllers;

/// <summary>Заявки на проекты.</summary>
public class ApplicationsController : Controller
{
    private readonly AppDbContext _db;
    private readonly ApplicationFacade _facade;

    public ApplicationsController(AppDbContext db, ApplicationFacade facade)
    {
        _db = db;
        _facade = facade;
    }

    public IActionResult Index()
    {
        var apps = _db.Applications
            .Include(a => a.Volunteer)
            .Include(a => a.Project)
            .OrderByDescending(a => a.AppliedAt)
            .ToList();
        return View(apps);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id, decimal hours = 4m)
    {
        await _facade.ConfirmAsync(id, hours);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id)
    {
        await _facade.RejectAsync(id);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Submit(int? projectId)
    {
        ViewBag.Projects = _db.Projects.OrderByDescending(p => p.Id).ToList();
        ViewBag.Volunteers = _db.Volunteers.ToList();
        ViewBag.SelectedProjectId = projectId ?? 0;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int projectId, int volunteerId)
    {
        if (projectId == 0 || volunteerId == 0)
        {
            ViewBag.Projects = _db.Projects.ToList();
            ViewBag.Volunteers = _db.Volunteers.ToList();
            ViewBag.SelectedProjectId = projectId;
            ModelState.AddModelError("", "Выберите проект и волонтёра");
            return View();
        }

        await _facade.SubmitAsync(volunteerId, projectId);
        return RedirectToAction(nameof(Index));
    }
}