// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates RGB and CMYK color management.
/// Shows SetTextColor, SetDrawColor, SetFillColor and their CMYK counterparts.
/// </summary>
public static class ColorsAndStyles
{
    public static void Run()
    {
        Console.WriteLine("=== Colors and Styles ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Colors and Styles", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        // ── RGB Text Colors ──────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 8, "1. RGB Text Colors", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 12);

        doc.SetTextColor(255, 0, 0);
        doc.Cell(0, 7, "Red text (255, 0, 0)", newLine: true);

        doc.SetTextColor(0, 128, 0);
        doc.Cell(0, 7, "Green text (0, 128, 0)", newLine: true);

        doc.SetTextColor(0, 0, 255);
        doc.Cell(0, 7, "Blue text (0, 0, 255)", newLine: true);

        doc.SetTextColor(255, 165, 0);
        doc.Cell(0, 7, "Orange text (255, 165, 0)", newLine: true);

        doc.SetTextColor(128, 0, 128);
        doc.Cell(0, 7, "Purple text (128, 0, 128)", newLine: true);
        doc.Ln(5);

        // ── CMYK Text Colors ─────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 8, "2. CMYK Text Colors", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 12);

        // Cyan (100% C)
        doc.SetTextColorCMYK(1.0, 0, 0, 0);
        doc.Cell(0, 7, "Cyan text (C=1, M=0, Y=0, K=0)", newLine: true);

        // Magenta (100% M)
        doc.SetTextColorCMYK(0, 1.0, 0, 0);
        doc.Cell(0, 7, "Magenta text (C=0, M=1, Y=0, K=0)", newLine: true);

        // Yellow (100% Y)
        doc.SetTextColorCMYK(0, 0, 1.0, 0);
        doc.Cell(0, 7, "Yellow text (C=0, M=0, Y=1, K=0)", newLine: true);

        // Rich black
        doc.SetTextColorCMYK(0.5, 0.5, 0.5, 1.0);
        doc.Cell(0, 7, "Rich black text (C=0.5, M=0.5, Y=0.5, K=1)", newLine: true);
        doc.Ln(5);

        // ── Filled Cells with Color Combos ───────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 8, "3. Fill + Border Color Combinations", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 11);

        // White text on dark blue fill with black border
        doc.SetTextColor(255, 255, 255);
        doc.SetFillColor(0, 51, 102);
        doc.SetDrawColor(0, 0, 0);
        doc.Cell(0, 8, "White on dark blue, black border", border: true, fill: true, newLine: true);
        doc.Ln(1);

        // Black text on light yellow fill with orange border
        doc.SetTextColor(0, 0, 0);
        doc.SetFillColor(255, 255, 200);
        doc.SetDrawColor(255, 165, 0);
        doc.Cell(0, 8, "Black on light yellow, orange border", border: true, fill: true, newLine: true);
        doc.Ln(1);

        // Dark green text on light green fill with green border
        doc.SetTextColor(0, 100, 0);
        doc.SetFillColor(200, 255, 200);
        doc.SetDrawColor(0, 128, 0);
        doc.Cell(0, 8, "Green text on light green, green border", border: true, fill: true, newLine: true);
        doc.Ln(1);

        // Red text on light pink fill with red border
        doc.SetTextColor(200, 0, 0);
        doc.SetFillColor(255, 220, 220);
        doc.SetDrawColor(200, 0, 0);
        doc.Cell(0, 8, "Red text on pink, red border", border: true, fill: true, newLine: true);
        doc.Ln(1);

        // CMYK fill: cyan background with magenta border
        doc.SetTextColor(0, 0, 0);
        doc.SetFillColorCMYK(0.3, 0, 0, 0);
        doc.SetDrawColorCMYK(0, 1.0, 0, 0);
        doc.Cell(0, 8, "CMYK: Cyan fill with magenta border", border: true, fill: true, newLine: true);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "colors_and_styles.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
