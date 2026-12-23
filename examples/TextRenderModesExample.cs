// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates PDF text render modes: Fill, Stroke, FillAndStroke, and Invisible.
/// Uses SetTextRenderMode() to control how text glyphs are painted.
/// </summary>
public static class TextRenderModesExample
{
    public static void Run()
    {
        Console.WriteLine("=== Text Render Modes Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Text Render Modes Demo";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // Title
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Text Rendering Modes", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(80, 80, 80);
        doc.MultiCell(0, 5,
            "PDF defines 8 text rendering modes that control how text glyphs are painted. " +
            "The most commonly used are Fill (default), Stroke (outline), FillAndStroke, " +
            "and Invisible (used for searchable-but-hidden OCR text).");
        doc.Ln(10);

        // Mode 0: Fill (default)
        DrawModeSection(doc, "Mode 0: Fill (default)",
            "Text is filled with the current fill color. This is the standard rendering.",
            TextRenderMode.Fill);

        // Mode 1: Stroke (outline)
        DrawModeSection(doc, "Mode 1: Stroke (outline only)",
            "Text glyphs are stroked (outlined) with the current stroke color and line width.",
            TextRenderMode.Stroke);

        // Mode 2: Fill and Stroke
        DrawModeSection(doc, "Mode 2: Fill and Stroke",
            "Text is both filled and stroked, creating a bold outlined effect.",
            TextRenderMode.FillAndStroke);

        // Mode 3: Invisible
        DrawModeSection(doc, "Mode 3: Invisible",
            "Text is neither filled nor stroked. Used for OCR layers in scanned documents.",
            TextRenderMode.Invisible);

        // Reset to default for subsequent content
        doc.SetTextRenderMode(TextRenderMode.Fill);
        doc.Ln(10);

        // Comparison row: all modes side by side
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 8, "Side-by-Side Comparison:", newLine: true);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.Bold, 28);
        doc.SetDrawColor(0, 0, 0);
        doc.SetLineWidth(0.3);

        // Fill
        doc.SetTextRenderMode(TextRenderMode.Fill);
        doc.SetTextColor(200, 50, 50);
        doc.Cell(45, 14, "Fill", newLine: false, align: TextAlign.Center);

        // Stroke
        doc.SetTextRenderMode(TextRenderMode.Stroke);
        doc.SetTextColor(50, 50, 200);
        doc.Cell(45, 14, "Stroke", newLine: false, align: TextAlign.Center);

        // FillAndStroke
        doc.SetTextRenderMode(TextRenderMode.FillAndStroke);
        doc.SetTextColor(50, 150, 50);
        doc.Cell(45, 14, "Both", newLine: false, align: TextAlign.Center);

        // Invisible (label it)
        doc.SetTextRenderMode(TextRenderMode.Invisible);
        doc.Cell(45, 14, "Hidden", newLine: true, align: TextAlign.Center);

        // Reset
        doc.SetTextRenderMode(TextRenderMode.Fill);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "text_render_modes_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
        Console.WriteLine("  Done.");
    }

    private static void DrawModeSection(PdfDocument doc, string title, string description, TextRenderMode mode)
    {
        // Section header
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetTextColor(0, 51, 102);
        doc.SetTextRenderMode(TextRenderMode.Fill);
        doc.Cell(0, 7, title, newLine: true);

        doc.SetFont("Helvetica", FontStyle.None, 9);
        doc.SetTextColor(80, 80, 80);
        doc.Cell(0, 5, description, newLine: true);
        doc.Ln(3);

        // Demonstrate the mode with large text
        doc.SetFont("Helvetica", FontStyle.Bold, 30);
        doc.SetTextColor(200, 50, 50);
        doc.SetDrawColor(0, 0, 0);
        doc.SetLineWidth(0.4);
        doc.SetTextRenderMode(mode);
        doc.Cell(0, 16, "TrinePDF", newLine: true);

        // Reset to fill for next section
        doc.SetTextRenderMode(TextRenderMode.Fill);
        doc.Ln(5);
    }
}
