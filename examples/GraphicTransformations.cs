// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates graphic transformations — rotated text watermark and scaled drawing.
/// </summary>
public static class GraphicTransformations
{
    public static void Run()
    {
        Console.WriteLine("=== Graphic Transformations ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Graphic Transformations", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        // ── Rotated text watermark ───────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 48);
        doc.SetTextColor(220, 220, 220); // light gray

        doc.StartTransform();
        doc.Rotate(45, 105, 148); // 45 degrees around page center
        doc.SetXY(40, 145);
        doc.Cell(130, 20, "DRAFT", align: TextAlign.Center);
        doc.StopTransform();

        // ── Normal text on top ───────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetTextColor(0, 0, 0);
        doc.SetXY(15, 35);
        doc.Cell(0, 6, "This page has a rotated 'DRAFT' watermark behind the content.", newLine: true);
        doc.Cell(0, 6, "Transformations use the PDF cm operator (concat matrix).", newLine: true);
        doc.Ln(8);

        // ── Scaled rectangle ─────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 7, "Scaled Drawing (2x):", newLine: true);
        doc.Ln(2);

        doc.SetDrawColor(0, 0, 200);
        doc.SetFillColor(200, 200, 255);

        // Draw a reference rectangle at normal scale
        doc.Rect(20, 70, 20, 10, DrawStyle.StrokeAndFill);

        doc.SetFont("Helvetica", FontStyle.None, 9);
        doc.SetXY(45, 72);
        doc.Cell(40, 6, "Original (20x10 mm)");

        // Draw the same rectangle scaled 2x around its top-left corner
        doc.StartTransform();
        doc.Scale(2, 2, 20, 90);
        doc.Rect(20, 90, 20, 10, DrawStyle.StrokeAndFill);
        doc.StopTransform();

        doc.SetXY(85, 95);
        doc.Cell(50, 6, "Scaled 2x (appears 40x20 mm)");

        // ── Skewed text ──────────────────────────────────────────────────
        doc.Ln(30);
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetXY(15, 130);
        doc.Cell(0, 7, "Skewed Text:", newLine: true);

        doc.SetFont("Helvetica", FontStyle.None, 14);
        doc.SetTextColor(128, 0, 0);

        doc.StartTransform();
        doc.Skew(15, 0, 20, 145);
        doc.SetXY(20, 145);
        doc.Cell(80, 8, "This text is skewed 15 degrees");
        doc.StopTransform();

        // ── Translated drawing ───────────────────────────────────────────
        doc.SetTextColor(0, 0, 0);
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetXY(15, 170);
        doc.Cell(0, 7, "Translated Drawing:", newLine: true);

        doc.SetDrawColor(0, 128, 0);
        doc.SetFillColor(200, 255, 200);

        // Original position
        doc.Rect(20, 185, 15, 15, DrawStyle.Stroke);
        doc.SetFont("Helvetica", FontStyle.None, 8);
        doc.SetXY(20, 202);
        doc.Cell(20, 5, "Original");

        // Translated copy
        doc.StartTransform();
        doc.Translate(40, 0); // shift right 40mm
        doc.SetDrawColor(0, 128, 0);
        doc.Rect(20, 185, 15, 15, DrawStyle.StrokeAndFill);
        doc.StopTransform();

        doc.SetXY(60, 202);
        doc.Cell(30, 5, "Translated +40mm");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "graphic_transformations.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
