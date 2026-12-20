using Microsoft.EntityFrameworkCore;
using VolunteerApp.Domain.Models;

namespace VolunteerApp.Data;

/// <summary>Контекст БД SQL Server.</summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Volunteer> Volunteers => Set<Volunteer>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Application> Applications => Set<Application>();
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<Certificate> Certificates => Set<Certificate>();
}