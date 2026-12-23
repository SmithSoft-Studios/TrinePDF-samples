// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates a 2-column newsletter layout with title and body text.
/// Uses SetColumns() for equal-width column layout with automatic column advancement.
/// </summary>
public static class MultiColumnLayout
{
    public static void Run()
    {
        Console.WriteLine("=== Multi-Column Layout ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.SetAutoPageBreak(true, 15);
        doc.AddPage();

        // ── Full-width title ─────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.Cell(0, 12, "The TrinePDF Times", newLine: true, align: TextAlign.Center);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(128, 128, 128);
        doc.Cell(0, 6, "Volume 1 - Issue 1 - Multi-Column Layout Demo", newLine: true, align: TextAlign.Center);
        doc.Ln(3);

        // Horizontal rule
        doc.SetDrawColor(0, 0, 0);
        var y = doc.GetY();
        doc.Line(15, y, 195, y);
        doc.Ln(5);

        // ── Enable 2-column layout ───────────────────────────────────────
        doc.SetTextColor(0, 0, 0);
        doc.SetColumns(2, gap: 8);

        // Column 1 content
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.Cell(0, 8, "Breaking News", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.MultiCell(0, 5,
            "TrinePDF now supports multi-column layouts! This feature allows developers " +
            "to create newsletter-style documents with equal-width columns. The text flows " +
            "naturally from one column to the next, and automatically advances to a new page " +
            "when all columns on the current page are full.");
        doc.Ln(3);

        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.Cell(0, 8, "How It Works", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.MultiCell(0, 5,
            "Simply call SetColumns(count, gap) to activate multi-column mode. " +
            "Cell and MultiCell automatically constrain their width to the current column. " +
            "When the bottom of the page is reached, text flows to the next column before " +
            "triggering a page break. Call ResetColumns() to return to single-column mode.");
        doc.Ln(3);

        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.Cell(0, 8, "Feature Highlights", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.MultiCell(0, 5,
            "Equal-width columns are computed automatically based on the page width, margins, " +
            "and the specified gap. The column manager tracks cursor position and handles " +
            "column advancement seamlessly. This makes it easy to produce professional " +
            "newsletter and report layouts with minimal code.");

        // ── Disable columns and add footer ───────────────────────────────
        doc.ResetColumns();
        doc.Ln(5);

        // Another horizontal rule
        y = doc.GetY();
        doc.Line(15, y, 195, y);
        doc.Ln(3);

        doc.SetFont("Helvetica", FontStyle.Italic, 9);
        doc.SetTextColor(128, 128, 128);
        doc.Cell(0, 5, "Published by TrinePDF - Open Source PDF Generation for .NET",
            newLine: true, align: TextAlign.Center);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "multi_column_layout.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
