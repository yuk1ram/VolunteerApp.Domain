using Microsoft.AspNetCore.Mvc;
using VolunteerApp.Data;
using VolunteerApp.Domain.Services;

namespace VolunteerApp.Web.Controllers;

/// <summary>Заявки.</summary>
public class ApplicationsController : Controller
{
    private readonly AppDbContext _db;
    private readonly ApplicationService _service;

    public ApplicationsController(AppDbContext db, ApplicationService service)
    {
        _db = db;
        _service = service;
    }

    public IActionResult Submit(int projectId)
    {
        ViewBag.ProjectId = projectId;
        ViewBag.Volunteers = _db.Volunteers.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Submit(int projectId, int volunteerId)
    {
        if (volunteerId == 0) return RedirectToAction(nameof(Submit), new { projectId });
        await _service.ApplyAsync(volunteerId, projectId);
        return RedirectToAction("Index", "Reports");
    }
}