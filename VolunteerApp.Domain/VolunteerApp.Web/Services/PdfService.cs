using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace VolunteerApp.Web.Services;

/// <summary>Генератор PDF-отчётов и сертификатов.</summary>
public class PdfService
{
    static PdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        QuestPDF.Settings.UseEnvironmentFonts = false;
    }

    /// <summary>Сводный PDF-отчёт по часам.</summary>
    public byte[] GenerateReportPdf(List<ReportRow> rows)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(12));

                page.Header().Column(col =>
                {
                    col.Item().Text("Сводный отчёт по отработанным часам").FontSize(18).Bold().AlignCenter();
                    col.Item().Text($"Дата: {DateTime.Now:dd.MM.yyyy HH:mm}").FontSize(10).AlignRight();
                    col.Item().PaddingBottom(10);
                });

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Волонтёр").Bold();
                        header.Cell().Element(CellStyle).Text("Проект").Bold();
                        header.Cell().Element(CellStyle).Text("Всего часов").Bold();
                    });

                    if (rows.Count == 0)
                    {
                        table.Cell().ColumnSpan(3).Padding(10).Text("Нет подтверждённых записей.").Italic();
                    }
                    else
                    {
                        foreach (var r in rows)
                        {
                            table.Cell().Element(CellStyle).Text(r.Volunteer);
                            table.Cell().Element(CellStyle).Text(r.Project);
                            table.Cell().Element(CellStyle).Text(r.TotalHours.ToString("0.##"));
                        }
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    /// <summary>PDF-сертификат волонтёра.</summary>
    public byte[] GenerateCertificate(string fullName, decimal hours, string projects)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(14));

                page.Content().Border(3).BorderColor(Colors.Blue.Medium).Padding(30).Column(col =>
                {
                    col.Item().AlignCenter().Text("СЕРТИФИКАТ").FontSize(32).Bold().FontColor(Colors.Blue.Darken2);
                    col.Item().PaddingTop(10).AlignCenter().Text("подтверждает, что").FontSize(14);
                    col.Item().PaddingTop(10).AlignCenter().Text(fullName).FontSize(22).Bold();
                    col.Item().PaddingTop(15).AlignCenter().Text("принял(а) участие в проектах:").FontSize(14);
                    col.Item().PaddingTop(5).AlignCenter().Text(string.IsNullOrWhiteSpace(projects) ? "—" : projects).FontSize(16).Italic();
                    col.Item().PaddingTop(20).AlignCenter().Text($"Отработано часов: {hours:0.##}").FontSize(16).Bold();
                    col.Item().PaddingTop(30).Row(row =>
                    {
                        row.RelativeItem().Text($"Дата выдачи: {DateTime.Now:dd.MM.yyyy}");
                        row.RelativeItem().AlignRight().Text("Подпись: ____________________");
                    });
                });
            });
        }).GeneratePdf();
    }

    private static IContainer CellStyle(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6).PaddingHorizontal(4);
}