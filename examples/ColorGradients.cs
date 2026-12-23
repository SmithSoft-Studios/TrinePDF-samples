// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates linear and radial gradient fills in PDF documents.
/// </summary>
public static class ColorGradients
{
    public static void Run()
    {
        Console.WriteLine("=== Color Gradients ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ─────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Color Gradients", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        // ── Section 1: Linear gradient (top to bottom) ────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(0, 7, "Linear Gradient (Top to Bottom)", newLine: true);
        doc.Ln(2);

        doc.LinearGradient(15, 45, 80, 40, 255, 0, 0, 0, 0, 255);

        // ── Section 2: Linear gradient (left to right) ────────────────────
        doc.SetXY(15, 92);
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(0, 7, "Linear Gradient (Left to Right)", newLine: true);
        doc.Ln(2);

        doc.LinearGradient(15, 105, 80, 40, 0, 200, 0, 255, 255, 0, GradientDirection.LeftToRight);

        // ── Section 3: Linear gradient (diagonal) ─────────────────────────
        doc.SetXY(15, 152);
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(0, 7, "Linear Gradient (Diagonal)", newLine: true);
        doc.Ln(2);

        doc.LinearGradient(15, 165, 80, 40, 128, 0, 255, 255, 128, 0, GradientDirection.TopLeftToBottomRight);

        // ── Section 4: Radial gradient ────────────────────────────────────
        doc.SetXY(15, 212);
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(0, 7, "Radial Gradient", newLine: true);
        doc.Ln(2);

        doc.RadialGradient(55, 245, 25, 255, 255, 255, 0, 0, 128);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "color_gradients.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
