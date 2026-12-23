// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates object transparency and blend modes.
/// Creates overlapping semi-transparent rectangles to show alpha blending.
/// </summary>
public static class Transparency
{
    public static void Run()
    {
        Console.WriteLine("=== Transparency and Blend Modes ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ─────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Object Transparency and Blend Modes", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        // ── Section 1: Overlapping semi-transparent rectangles ────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 7, "Semi-transparent Overlapping Rectangles", newLine: true);
        doc.Ln(3);

        // Red rectangle (50% opacity)
        doc.SetAlpha(0.5);
        doc.SetFillColor(255, 0, 0);
        doc.Rect(20, 50, 60, 60, DrawStyle.Fill);

        // Green rectangle (50% opacity), overlapping red
        doc.SetAlpha(0.5);
        doc.SetFillColor(0, 255, 0);
        doc.Rect(50, 50, 60, 60, DrawStyle.Fill);

        // Blue rectangle (50% opacity), overlapping both
        doc.SetAlpha(0.5);
        doc.SetFillColor(0, 0, 255);
        doc.Rect(35, 70, 60, 60, DrawStyle.Fill);

        // Reset to fully opaque
        doc.SetAlpha(1.0);

        // ── Section 2: Blend modes ────────────────────────────────────────
        doc.SetXY(15, 145);
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "Blend Modes", newLine: true);
        doc.Ln(3);

        var blendModes = new[]
        {
            BlendMode.Normal,
            BlendMode.Multiply,
            BlendMode.Screen,
            BlendMode.Overlay,
            BlendMode.Darken,
            BlendMode.Lighten
        };

        double startX = 20;
        double startY = 165;
        double rectW = 25;
        double rectH = 25;
        double spacing = 30;

        doc.SetFont("Helvetica", FontStyle.None, 8);

        for (int i = 0; i < blendModes.Length; i++)
        {
            double x = startX + (i * spacing);

            // Base rectangle (yellow, fully opaque)
            doc.SetAlpha(1.0);
            doc.SetFillColor(255, 255, 0);
            doc.Rect(x, startY, rectW, rectH, DrawStyle.Fill);

            // Overlapping rectangle (blue, 70% opacity, with blend mode)
            doc.SetAlpha(0.7, blendModes[i]);
            doc.SetFillColor(0, 0, 255);
            doc.Rect(x + 8, startY + 8, rectW, rectH, DrawStyle.Fill);

            // Label
            doc.SetAlpha(1.0);
            doc.SetTextColor(0, 0, 0);
            doc.SetXY(x, startY + rectH + 12);
            doc.Cell(rectW + 8, 4, blendModes[i].ToString());
        }

        // ── Section 3: Gradient opacity ───────────────────────────────────
        doc.SetXY(15, 215);
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 7, "Gradient Opacity (10% to 100%)", newLine: true);
        doc.Ln(3);

        double barX = 20;
        double barY = 230;
        double barWidth = 15;
        double barHeight = 40;

        for (int i = 1; i <= 10; i++)
        {
            double opacity = i / 10.0;
            doc.SetAlpha(opacity);
            doc.SetFillColor(0, 100, 200);
            doc.Rect(barX + ((i - 1) * (barWidth + 2)), barY, barWidth, barHeight, DrawStyle.Fill);
        }

        // Reset and add labels
        doc.SetAlpha(1.0);
        doc.SetFont("Helvetica", FontStyle.None, 7);
        doc.SetTextColor(0, 0, 0);
        for (int i = 1; i <= 10; i++)
        {
            doc.SetXY(barX + ((i - 1) * (barWidth + 2)), barY + barHeight + 2);
            doc.Cell(barWidth, 4, $"{i * 10}%");
        }

        var outputPath = Path.Combine(AppContext.BaseDirectory, "transparency.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
