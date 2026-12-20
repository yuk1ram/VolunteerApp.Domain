using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VolunteerApp.Data;
using VolunteerApp.Web.Services;

namespace VolunteerApp.Web.Controllers;

/// <summary>Сертификаты.</summary>
public class CertificateController : Controller
{
    private readonly AppDbContext _db;
    private readonly PdfService _pdf;

    public CertificateController(AppDbContext db, PdfService pdf)
    {
        _db = db;
        _pdf = pdf;
    }

    /// <summary>Скачать PDF-сертификат волонтёра.</summary>
    public IActionResult Generate(int volunteerId)
    {
        var v = _db.Volunteers.FirstOrDefault(x => x.Id == volunteerId);
        if (v == null) return NotFound();

        var logs = _db.ActivityLogs
            .Include(a => a.Project)
            .Where(a => a.VolunteerId == volunteerId && a.Status == "Approved")
            .ToList();

        var hours = logs.Sum(a => a.Hours);
        var projects = string.Join(", ", logs
            .Select(a => a.Project?.Title)
            .Where(t => !string.IsNullOrEmpty(t))
            .Distinct());

        var bytes = _pdf.GenerateCertificate(v.FullName, hours, projects);
        return File(bytes, "application/pdf", $"certificate_{volunteerId}.pdf");
    }
}