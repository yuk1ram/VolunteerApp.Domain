using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using VolunteerApp.Data;
using VolunteerApp.Data.Repositories;
using VolunteerApp.Domain.Generics;
using VolunteerApp.Domain.Services;
using VolunteerApp.Web.Services;

var builder = WebApplication.CreateBuilder(args);

QuestPDF.Settings.License = LicenseType.Community;

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer("Server=(LocalDb)\\MSSQLLocalDB;Database=VolunteerDb;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ProjectRepository>();

builder.Services.AddScoped<ApplicationFacade>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<PdfService>();

builder.Services.AddControllersWithViews()
    .AddRazorOptions(options =>
    {
        // Ищем представления в папке VolunteerApp.Web/Views (и в корневой Views как запасной вариант)
        options.ViewLocationFormats.Insert(0, "/VolunteerApp.Web/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(1, "/VolunteerApp.Web/Views/Shared/{0}.cshtml");
        options.ViewLocationFormats.Insert(2, "/Views/{1}/{0}.cshtml");
        options.ViewLocationFormats.Insert(3, "/Views/Shared/{0}.cshtml");
    });

var app = builder.Build();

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
            new VolunteerApp.Domain.Models.Project { Title = "Чистый парк", Description = "Уборка парка", Category = "Экология", Location = "Центральный парк", MaxParticipants = 10, Status = "Planned" },
            new VolunteerApp.Domain.Models.Project { Title = "Помощь приюту", Description = "Помощь животным", Category = "Социальная помощь", Location = "Приют №1", MaxParticipants = 5, Status = "Planned" }
        );
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();