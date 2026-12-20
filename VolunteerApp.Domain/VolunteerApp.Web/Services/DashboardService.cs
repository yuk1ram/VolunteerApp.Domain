using Microsoft.EntityFrameworkCore;
using VolunteerApp.Data;

namespace VolunteerApp.Web.Services;

/// <summary>Строка отчёта.</summary>
public record ReportRow(string Volunteer, string Project, decimal TotalHours);

/// <summary>Сервис отчётов.</summary>
public class DashboardService
{
    private readonly AppDbContext _db;
    public DashboardService(AppDbContext db) => _db = db;

    /// <summary>Сводка по подтверждённым часам.</summary>
    public async Task<List<ReportRow>> GetSummaryAsync()
    {
        var raw = await _db.ActivityLogs
            .Where(a => a.Status == "Approved")
            .Select(a => new
            {
                VolunteerName = a.Volunteer!.FullName,
                ProjectTitle = a.Project!.Title,
                a.Hours
            })
            .ToListAsync();

        return raw
            .GroupBy(x => new { x.VolunteerName, x.ProjectTitle })
            .Select(g => new ReportRow(
                g.Key.VolunteerName,
                g.Key.ProjectTitle,
                g.Sum(x => x.Hours)))
            .OrderBy(r => r.Volunteer)
            .ToList();
    }
}