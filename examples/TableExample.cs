// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Tables;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates table layout rendering with headers, styling, and page breaks.
/// </summary>
public static class TableExample
{
    public static void Run()
    {
        Console.WriteLine("=== Table Layout Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Table Layout Example", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // ── Simple table ─────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "1. Simple Product Table", newLine: true);
        doc.Ln(2);

        var headerStyle = new CellStyle
        {
            BackgroundColor = PdfColor.RGB(52, 73, 94),
            TextColor = PdfColor.White,
            TextAlignment = TextAlign.Center
        };
        headerStyle.SetBorders(0.5);
        headerStyle.SetPadding(2);

        var dataStyle = CellStyle.Default;
        dataStyle.SetPadding(2);

        var rightAlignStyle = CellStyle.Default;
        rightAlignStyle.SetPadding(2);
        rightAlignStyle.TextAlignment = TextAlign.Right;

        var table = new TableBuilder()
            .SetColumns(
                new TableColumn(50, ColumnType.Absolute),
                new TableColumn(0, ColumnType.Auto),
                new TableColumn(25, ColumnType.Percentage))
            .SetTableStyle(new TableStyle
            {
                DefaultBorderWidth = 0.5,
                DefaultPadding = 2,
                DefaultFontSize = 10,
                DefaultFontFamily = "Helvetica"
            })
            .AddHeaderRow()
                .AddCell("Product", style: headerStyle)
                .AddCell("Description", style: headerStyle)
                .AddCell("Price", style: headerStyle)
            .AddRow()
                .AddCell("Widget A", style: dataStyle)
                .AddCell("Standard widget with basic features", style: dataStyle)
                .AddCell("$19.99", style: rightAlignStyle)
            .AddRow()
                .AddCell("Widget B", style: dataStyle)
                .AddCell("Premium widget with extended warranty", style: dataStyle)
                .AddCell("$49.99", style: rightAlignStyle)
            .AddRow()
                .AddCell("Widget C", style: dataStyle)
                .AddCell("Enterprise-grade widget for large deployments", style: dataStyle)
                .AddCell("$199.99", style: rightAlignStyle)
            .Build();

        doc.SetFont("Helvetica", FontStyle.None, 10);
        double tableWidth = 180; // page width minus margins
        var engine = new TableLayoutEngine();
        engine.Render(doc, table, doc.Margins.Left, doc.GetY(), tableWidth);

        // ── Multi-page table with header repetition ──────────────────────
        doc.Ln(10);
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "2. Multi-Page Table with Header Repetition", newLine: true);
        doc.Ln(2);

        var longTableBuilder = new TableBuilder()
            .SetColumns(
                new TableColumn(20, ColumnType.Absolute),
                new TableColumn(60, ColumnType.Absolute),
                new TableColumn(0, ColumnType.Auto),
                new TableColumn(30, ColumnType.Absolute))
            .SetTableStyle(new TableStyle
            {
                DefaultFontSize = 9,
                DefaultFontFamily = "Helvetica"
            })
            .AddHeaderRow()
                .AddCell("#", style: headerStyle)
                .AddCell("Name", style: headerStyle)
                .AddCell("Notes", style: headerStyle)
                .AddCell("Status", style: headerStyle);

        for (int i = 1; i <= 50; i++)
        {
            longTableBuilder.AddRow()
                .AddCell(i.ToString(), style: dataStyle)
                .AddCell($"Item {i}", style: dataStyle)
                .AddCell($"Description for item number {i}", style: dataStyle)
                .AddCell(i % 3 == 0 ? "Inactive" : "Active", style: dataStyle);
        }

        var longTable = longTableBuilder.Build();

        doc.SetFont("Helvetica", FontStyle.None, 9);
        engine.Render(doc, longTable, doc.Margins.Left, doc.GetY(), tableWidth);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "table_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
