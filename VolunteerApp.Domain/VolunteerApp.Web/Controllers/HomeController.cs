using Microsoft.AspNetCore.Mvc;

namespace VolunteerApp.Web.Controllers;

/// <summary>Главная.</summary>
public class HomeController : Controller
{
    public IActionResult Index() => View();
    public IActionResult About() => View();
}