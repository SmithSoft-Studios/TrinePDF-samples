// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Charting;
using TrinePDF.Colors;
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates charting capabilities: bar, line, pie, and scatter charts.
/// </summary>
public static class ChartingExample
{
    public static void Run()
    {
        Console.WriteLine("=== Charting Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "Charting Example", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        // ── Bar Chart ──────────────────────────────────────────────────
        var barChart = new ChartBuilder()
            .SetType(ChartType.Bar)
            .SetTitle("Revenue by Quarter")
            .AddSeries("2025", [
                new DataPoint(1, 150, "Q1"),
                new DataPoint(2, 200, "Q2"),
                new DataPoint(3, 175, "Q3"),
                new DataPoint(4, 250, "Q4"),
            ])
            .SetXAxis(x => x.Title = "Quarter")
            .SetYAxis(y => { y.Title = "Revenue ($K)"; y.Min = 0; })
            .SetLegend(LegendPosition.Bottom)
            .Build();

        doc.RenderChart(barChart, 15, doc.GetY(), 80, 60);

        // ── Pie Chart ──────────────────────────────────────────────────
        var pieChart = new ChartBuilder()
            .SetType(ChartType.Pie)
            .SetTitle("Market Share")
            .AddSeries("Share", [
                new DataPoint(0, 45, "Product A"),
                new DataPoint(1, 30, "Product B"),
                new DataPoint(2, 15, "Product C"),
                new DataPoint(3, 10, "Other"),
            ])
            .SetLegend(LegendPosition.Right)
            .SetColors([
                PdfColor.RGB(66, 133, 244),
                PdfColor.RGB(234, 67, 53),
                PdfColor.RGB(251, 188, 4),
                PdfColor.RGB(52, 168, 83),
            ])
            .Build();

        doc.RenderChart(pieChart, 105, doc.GetY(), 80, 60);

        doc.SetY(doc.GetY() + 70);

        // ── Line Chart ─────────────────────────────────────────────────
        var lineChart = new ChartBuilder()
            .SetType(ChartType.Line)
            .SetTitle("Temperature Comparison")
            .AddSeries("City A", [
                new DataPoint(1, 5), new DataPoint(2, 8),
                new DataPoint(3, 14), new DataPoint(4, 20),
            ])
            .AddSeries("City B", [
                new DataPoint(1, 10), new DataPoint(2, 12),
                new DataPoint(3, 18), new DataPoint(4, 25),
            ])
            .SetXAxis(x => x.Labels = ["Jan", "Apr", "Jul", "Oct"])
            .SetYAxis(y => y.Title = "Temp (C)")
            .Build();

        doc.RenderChart(lineChart, 15, doc.GetY(), 170, 80);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "charting_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
