// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Flow;
using TrinePDF.Tables;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates the FlowDocument automatic layout model with sections, paragraphs,
/// styled runs, tables, and pagination.
/// </summary>
public static class FlowDocumentExample
{
    public static void Run()
    {
        Console.WriteLine("=== FlowDocument Example ===");

        var flow = new FlowDocument();

        // Set default style
        flow.DefaultStyle = new FlowStyle
        {
            FontFamily = "Helvetica",
            FontSize = 11,
            Color = PdfColor.Black,
            Alignment = TextAlign.Left,
            SpaceAfter = 3,
            LineSpacing = 1.2
        };

        // ── Title section ──────────────────────────────────────────────
        var intro = flow.AddSection("Introduction");

        intro.AddParagraph("Annual Report 2025", new FlowStyle
        {
            FontSize = 24,
            FontStyle = FontStyle.Bold,
            Alignment = TextAlign.Center,
            SpaceAfter = 10
        });

        intro.AddParagraph("This document provides a comprehensive overview of our company's " +
            "performance during the fiscal year 2025. Revenue grew 15% year-over-year, " +
            "and the customer base expanded to 50,000 active users.");

        // ── Mixed-style paragraph ──────────────────────────────────────
        var details = flow.AddSection("Details");

        details.AddParagraph("Key Highlights", new FlowStyle
        {
            FontSize = 16,
            FontStyle = FontStyle.Bold,
            SpaceBefore = 8,
            SpaceAfter = 5
        });

        var para = details.AddParagraph();
        para.AddRun("Revenue: ");
        para.AddRun("$12.5M", new FlowStyle { FontStyle = FontStyle.Bold, Color = PdfColor.RGB(0, 128, 0) });
        para.AddRun(" (up 15% from $10.9M in 2024)");

        // ── Table section ──────────────────────────────────────────────
        var dataSection = flow.AddSection("Data");

        dataSection.AddParagraph("Quarterly Breakdown", new FlowStyle
        {
            FontSize = 14,
            FontStyle = FontStyle.Bold,
            SpaceBefore = 5,
            SpaceAfter = 3
        });

        var table = dataSection.AddTable();
        table.Builder
            .SetColumns(
                new TableColumn(30, ColumnType.Absolute),
                new TableColumn(50, ColumnType.Absolute),
                new TableColumn(0, ColumnType.Auto))
            .AddHeaderRow()
                .AddCell("Quarter")
                .AddCell("Revenue")
                .AddCell("Growth")
            .AddRow()
                .AddCell("Q1")
                .AddCell("$2.8M")
                .AddCell("+12%")
            .AddRow()
                .AddCell("Q2")
                .AddCell("$3.1M")
                .AddCell("+15%")
            .AddRow()
                .AddCell("Q3")
                .AddCell("$3.0M")
                .AddCell("+14%")
            .AddRow()
                .AddCell("Q4")
                .AddCell("$3.6M")
                .AddCell("+18%");

        // Render to a new PdfDocument
        using var doc = flow.RenderToPdf();

        var outputPath = Path.Combine(AppContext.BaseDirectory, "flow_document.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Generated {doc.Pages.Count} page(s)");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
