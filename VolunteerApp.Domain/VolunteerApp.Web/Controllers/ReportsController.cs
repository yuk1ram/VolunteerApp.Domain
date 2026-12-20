using Microsoft.AspNetCore.Mvc;
using VolunteerApp.Web.Services;

namespace VolunteerApp.Web.Controllers;

/// <summary>Отчёты.</summary>
public class ReportsController : Controller
{
    private readonly DashboardService _dashboard;
    private readonly PdfService _pdf;

    public ReportsController(DashboardService dashboard, PdfService pdf)
    {
        _dashboard = dashboard;
        _pdf = pdf;
    }

    /// <summary>Страница сводного отчёта.</summary>
    public async Task<IActionResult> Index()
        => View(await _dashboard.GetSummaryAsync());

    /// <summary>Скачать сводный отчёт в PDF.</summary>
    public async Task<IActionResult> DownloadPdf()
    {
        var rows = await _dashboard.GetSummaryAsync();
        var bytes = _pdf.GenerateReportPdf(rows);
        return File(bytes, "application/pdf", $"volunteer_report_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }
}