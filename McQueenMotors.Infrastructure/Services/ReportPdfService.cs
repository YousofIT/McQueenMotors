using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using McQueenMotors.Application.DTOs;
using McQueenMotors.Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace McQueenMotors.Infrastructure.Services;

public class ReportPdfService : IReportPdfService
{
    public byte[] GeneratePdf(ReportDto report)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = QuestPDF.Fluent.Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);

                page.Header()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("McQueen Motors")
                            .FontSize(20)
                            .Bold();

                        column.Item()
                            .Text("SALGSRAPPORT")
                            .FontSize(16)
                            .Bold();

                        column.Item()
                            .PaddingTop(5)
                            .Text(
                                $"Periode: {report.FromDate:dd-MM-yyyy} - " +
                                $"{report.ToDate:dd-MM-yyyy}");
                    });

                page.Content()
                    .PaddingVertical(20)
                    .Column(column =>
                    {
                        column.Spacing(15);

                        column.Item()
                            .Text("Opsummering")
                            .FontSize(14)
                            .Bold();

                        column.Item()
                            .Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn();
                                    columns.RelativeColumn();
                                });

                                AddSummaryRow(
                                    table,
                                    "Solgte biler",
                                    report.TotalSoldCars.ToString());

                                AddSummaryRow(
                                    table,
                                    "Omsætning",
                                    FormatCurrency(report.TotalRevenue));

                                AddSummaryRow(
                                    table,
                                    "Samlede omkostninger",
                                    FormatCurrency(report.TotalCosts));

                                AddSummaryRow(
                                    table,
                                    "Fortjeneste",
                                    FormatCurrency(report.TotalProfit));
                            });

                        column.Item()
                            .PaddingTop(10)
                            .Text("Salg")
                            .FontSize(14)
                            .Bold();

                        column.Item()
                            .Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2);
                                    columns.RelativeColumn(1.2f);
                                    columns.RelativeColumn(1.2f);
                                    columns.RelativeColumn(1.3f);
                                    columns.RelativeColumn(1.3f);
                                });

                                table.Header(header =>
                                {
                                    AddHeaderCell(header, "Bil");
                                    AddHeaderCell(header, "Nummerplade");
                                    AddHeaderCell(header, "Dato");
                                    AddHeaderCell(header, "Salgspris");
                                    AddHeaderCell(header, "Fortjeneste");
                                });

                                foreach (var sale in report.Sales)
                                {
                                    AddBodyCell(table, sale.CarName);
                                    AddBodyCell(table, sale.RegistrationNumber);
                                    AddBodyCell(
                                        table,
                                        sale.SaleDate.ToString("dd-MM-yyyy"));
                                    AddBodyCell(
                                        table,
                                        FormatCurrency(sale.SalePrice));
                                    AddBodyCell(
                                        table,
                                        FormatCurrency(sale.Profit));
                                }
                            });
                    });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.Span(
                            $"Genereret {DateTime.Now:dd-MM-yyyy} | ");

                        text.Span("McQueen Motors");
                    });
            });
        });

        return document.GeneratePdf();
    }

    private static void AddSummaryRow(
        TableDescriptor table,
        string label,
        string value)
    {
        table.Cell()
            .BorderBottom(1)
            .Padding(6)
            .Text(label)
            .Bold();

        table.Cell()
            .BorderBottom(1)
            .Padding(6)
            .AlignRight()
            .Text(value);
    }

    private static void AddHeaderCell(
        TableCellDescriptor header,
        string text)
    {
        header.Cell()
            .BorderBottom(1)
            .Padding(5)
            .Text(text)
            .Bold();
    }

    private static void AddBodyCell(
        TableDescriptor table,
        string text)
    {
        table.Cell()
            .BorderBottom(1)
            .Padding(5)
            .Text(text);
    }

    private static string FormatCurrency(decimal amount)
    {
        return $"{amount:N0} kr.";
    }
}