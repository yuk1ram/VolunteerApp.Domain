using Microsoft.EntityFrameworkCore;
using VolunteerApp.Data;
using VolunteerApp.Data.Repositories;
using VolunteerApp.Domain.Generics;
using VolunteerApp.Domain.Services;
using VolunteerApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// ВРЕМЕННО: строка подключения прямо здесь, чтобы не зависеть от appsettings.json
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer("Server=(LocalDb)\\MSSQLLocalDB;Database=VolunteerDb;Trusted_Connection=True;TrustServerCertificate=True;"));

// Репозитории
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ProjectRepository>();

// Сервисы
builder.Services.AddScoped<ApplicationService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<PdfService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Инициализация БД и начальные данные
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Volunteers.Any())
    {
        db.Volunteers.AddRange(
            new VolunteerApp.Domain.Models.Volunteer { FullName = "Анна Смирнова", Email = "anna@mail.ru", Age = 22, Skills = "Медицина, Первая помощь" },
            new VolunteerApp.Domain.Models.Volunteer { FullName = "Дмитрий Козлов", Email = "dmitry@mail.ru", Age = 28, Skills = "Водитель, Логистика" },
            new VolunteerApp.Domain.Models.Volunteer { FullName = "Сепченко Снежана Васильевна", Email = "snejana@mail.ru", Age = 17, Skills = "Повариха" }
        );
        db.Projects.AddRange(
            new VolunteerApp.Domain.Models.Project { Title = "Чистый парк", Description = "Уборка парка", Location = "Центральный парк", MaxParticipants = 10 },
            new VolunteerApp.Domain.Models.Project { Title = "Помощь приюту", Description = "Помощь животным", Location = "Приют №1", MaxParticipants = 5 }
        );
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();