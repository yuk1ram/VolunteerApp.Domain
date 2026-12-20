using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace VolunteerApp.Web.Services;

/// <summary>Генератор PDF-отчётов и сертификатов.</summary>
public class PdfService
{
    static PdfService()
    {
        // Бесплатная лицензия для курсового/учебного проекта
        QuestPDF.Settings.License = LicenseType.Community;
    }

    /// <summary>Генерирует сводный PDF-отчёт по часам.</summary>
    /// <param name="rows">Строки отчёта.</param>
    public byte[] GenerateReportPdf(List<ReportRow> rows)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(12).FontFamily("Arial"));

                page.Header().Element(c => c.Column(col =>
                {
                    col.Item().Text("Сводный отчёт по отработанным часам")
                        .FontSize(18).Bold().AlignCenter();
                    col.Item().Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}")
                        .FontSize(10).AlignRight();
                    col.Item().PaddingBottom(10);
                }));

                page.Content().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3); // Волонтёр
                        columns.RelativeColumn(3); // Проект
                        columns.RelativeColumn(2); // Часов
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Волонтёр").Bold();
                        header.Cell().Element(CellStyle).Text("Проект").Bold();
                        header.Cell().Element(CellStyle).Text("Всего часов").Bold();
                    });

                    if (rows.Count == 0)
                    {
                        table.Cell().ColumnSpan(3).Padding(10)
                            .Text("Нет подтверждённых записей.").Italic();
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

    /// <summary>Генерирует PDF-сертификат волонтёра.</summary>
    /// <param name="fullName">ФИО волонтёра.</param>
    /// <param name="hours">Отработано часов.</param>
    /// <param name="projects">Список проектов через запятую.</param>
    public byte[] GenerateCertificate(string fullName, decimal hours, string projects)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(14).FontFamily("Arial"));

                page.Content().Border(3).BorderColor(Colors.Blue.Medium)
                    .Padding(30).Column(col =>
                    {
                        col.Item().AlignCenter().Text("СЕРТИФИКАТ")
                            .FontSize(32).Bold().FontColor(Colors.Blue.Darken2);

                        col.Item().PaddingTop(10).AlignCenter()
                            .Text("подтверждает, что").FontSize(14);

                        col.Item().PaddingTop(10).AlignCenter()
                            .Text(fullName).FontSize(22).Bold();

                        col.Item().PaddingTop(15).AlignCenter()
                            .Text("принял(а) участие в волонтёрских проектах:").FontSize(14);

                        col.Item().PaddingTop(5).AlignCenter()
                            .Text(string.IsNullOrWhiteSpace(projects) ? "—" : projects)
                            .FontSize(16).Italic();

                        col.Item().PaddingTop(20).AlignCenter()
                            .Text($"Общее количество отработанных часов: {hours:0.##}")
                            .FontSize(16).Bold();

                        col.Item().PaddingTop(30).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Дата выдачи: ____________________");
                                c.Item().PaddingTop(10).Text($"Организация: Волонтёр-Портал");
                            });
                            row.RelativeItem().AlignRight().Column(c =>
                            {
                                c.Item().Text("Подпись: ____________________");
                                c.Item().PaddingTop(10).Text($"Выдан: {DateTime.Now:dd.MM.yyyy}");
                            });
                        });
                    });
            });
        }).GeneratePdf();
    }

    private static IContainer CellStyle(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6).PaddingHorizontal(4);
}