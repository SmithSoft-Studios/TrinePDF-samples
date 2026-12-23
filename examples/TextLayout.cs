// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates text layout with Cell, MultiCell, and Write.
/// Shows alignment options, borders, fills, and inline mixed styles.
/// </summary>
public static class TextLayout
{
    public static void Run()
    {
        Console.WriteLine("=== Text Layout ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "Text Layout Examples", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        // ── Cell: single-line with different alignments ──────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "1. Cell Alignment", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetDrawColor(0, 0, 0);

        // Left-aligned cell with border
        doc.Cell(60, 8, "Left-aligned", border: true, newLine: false, align: TextAlign.Left);

        // Center-aligned cell with border
        doc.Cell(60, 8, "Centered", border: true, newLine: false, align: TextAlign.Center);

        // Right-aligned cell with border
        doc.Cell(60, 8, "Right-aligned", border: true, newLine: true, align: TextAlign.Right);
        doc.Ln(5);

        // ── Cell: borders and fills ──────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "2. Borders and Fills", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 11);

        // Border only
        doc.Cell(55, 8, "Border only", border: true, newLine: false);

        // Fill only (light blue background)
        doc.SetFillColor(200, 220, 255);
        doc.Cell(55, 8, "Fill only", fill: true, newLine: false);

        // Both border and fill (light green)
        doc.SetFillColor(200, 255, 200);
        doc.SetDrawColor(0, 128, 0);
        doc.Cell(55, 8, "Border + Fill", border: true, fill: true, newLine: true);
        doc.Ln(5);

        // ── MultiCell: wrapping paragraph ────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetDrawColor(0, 0, 0);
        doc.Cell(0, 8, "3. MultiCell (Word Wrapping)", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "This paragraph is rendered using MultiCell, which automatically wraps text " +
            "to fit within the specified width. When the text exceeds the available " +
            "horizontal space, it flows onto the next line. This is ideal for body " +
            "text, descriptions, and any content of variable length.");
        doc.Ln(3);

        // MultiCell with border and centered alignment
        doc.SetFillColor(255, 255, 220);
        doc.MultiCell(0, 6,
            "This MultiCell has both a border and a fill, with center alignment. " +
            "Notice how each wrapped line gets its own bordered cell.",
            border: true, align: TextAlign.Center, fill: true);
        doc.Ln(5);

        // ── Write: inline mixed styles ───────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetFillColor(255, 255, 255);
        doc.Cell(0, 8, "4. Write (Inline Mixed Styles)", newLine: true);
        doc.Ln(2);

        // Write outputs text inline without resetting the cursor to a new line
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Write(7, "This sentence has ");

        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Write(7, "bold");

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Write(7, ", ");

        doc.SetFont("Helvetica", FontStyle.Italic, 11);
        doc.Write(7, "italic");

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Write(7, ", and ");

        doc.SetFont("Helvetica", FontStyle.Bold | FontStyle.Italic, 11);
        doc.Write(7, "bold-italic");

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Write(7, " text mixed inline using Write().");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "text_layout.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
