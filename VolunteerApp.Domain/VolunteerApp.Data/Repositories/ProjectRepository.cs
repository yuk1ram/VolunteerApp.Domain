using Microsoft.EntityFrameworkCore;
using VolunteerApp.Domain.Models;

namespace VolunteerApp.Data.Repositories;

/// <summary>Репозиторий проектов.</summary>
public class ProjectRepository : Repository<Project>
{
    private readonly AppDbContext _db;
    public ProjectRepository(AppDbContext db) : base(db) => _db = db;

    /// <summary>Все проекты.</summary>
    public Task<List<Project>> GetAllWithOrganizersAsync() =>
        _db.Projects.ToListAsync();
}