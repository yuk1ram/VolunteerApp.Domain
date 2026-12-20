using VolunteerApp.Domain.Generics;
using VolunteerApp.Domain.Models;

namespace VolunteerApp.Domain.Services;

/// <summary>Фасад управления заявками (паттерн Facade).</summary>
public class ApplicationFacade
{
    private readonly IRepository<Application> _apps;
    private readonly IRepository<ActivityLog> _logs;

    public ApplicationFacade(IRepository<Application> apps, IRepository<ActivityLog> logs)
    {
        _apps = apps;
        _logs = logs;
    }

    /// <summary>Все заявки.</summary>
    public Task<List<Application>> GetAllAsync() => _apps.GetAllAsync();

    /// <summary>Подать заявку (часы не начисляются до подтверждения).</summary>
    public async Task<bool> SubmitAsync(int volunteerId, int projectId)
    {
        var existing = await _apps.FindAsync(a => a.VolunteerId == volunteerId && a.ProjectId == projectId);
        if (existing.Any()) return false;

        await _apps.AddAsync(new Application
        {
            VolunteerId = volunteerId,
            ProjectId = projectId,
            Status = "Pending",
            AppliedAt = DateTime.UtcNow
        });
        return true;
    }

    /// <summary>Подтвердить заявку и начислить часы.</summary>
    public async Task ConfirmAsync(int applicationId, decimal hours = 4m)
    {
        var app = await _apps.GetByIdAsync(applicationId);
        if (app == null || app.Status == "Approved") return;

        app.Status = "Approved";
        await _apps.UpdateAsync(app);

        await _logs.AddAsync(new ActivityLog
        {
            VolunteerId = app.VolunteerId,
            ProjectId = app.ProjectId,
            Hours = hours,
            Date = DateTime.Today,
            Description = "Подтверждённая заявка",
            Status = "Approved"
        });
    }

    /// <summary>Отклонить заявку.</summary>
    public async Task RejectAsync(int applicationId)
    {
        var app = await _apps.GetByIdAsync(applicationId);
        if (app == null) return;
        app.Status = "Rejected";
        await _apps.UpdateAsync(app);
    }
}