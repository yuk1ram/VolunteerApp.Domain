using VolunteerApp.Domain.Generics;
using VolunteerApp.Domain.Models;

namespace VolunteerApp.Domain.Services;

/// <summary>Сервис заявок.</summary>
public class ApplicationService
{
    private readonly IRepository<Application> _apps;
    private readonly IRepository<ActivityLog> _logs;

    public ApplicationService(IRepository<Application> apps, IRepository<ActivityLog> logs)
    {
        _apps = apps;
        _logs = logs;
    }

    /// <summary>Подать заявку и добавить часы для отчёта.</summary>
    public async Task<bool> ApplyAsync(int volunteerId, int projectId, decimal hours = 4m)
    {
        var existing = await _apps.FindAsync(a => a.VolunteerId == volunteerId && a.ProjectId == projectId);
        if (existing.Any()) return false;

        await _apps.AddAsync(new Application
        {
            VolunteerId = volunteerId,
            ProjectId = projectId,
            Status = "Pending"
        });

        await _logs.AddAsync(new ActivityLog
        {
            VolunteerId = volunteerId,
            ProjectId = projectId,
            Hours = hours,
            Description = "Работа по заявке",
            Status = "Approved"
        });
        return true;
    }
}