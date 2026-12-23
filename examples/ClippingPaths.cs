// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates rectangular and circular clipping regions in PDF documents.
/// </summary>
public static class ClippingPaths
{
    public static void Run()
    {
        Console.WriteLine("=== Clipping Paths ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ─────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Clipping Paths", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        // ── Section 1: Rectangular clip ───────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(0, 7, "Rectangular Clip (lines clipped to box)", newLine: true);
        doc.Ln(2);

        doc.BeginClipRect(20, 45, 60, 40);

        // Draw lines that extend beyond the clip region
        doc.SetDrawColor(255, 0, 0);
        for (int i = 0; i < 20; i++)
        {
            doc.Line(0, 40 + i * 5, 200, 40 + i * 5);
        }

        doc.EndClip();

        // ── Section 2: Circular clip ──────────────────────────────────────
        doc.SetXY(15, 92);
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "Circular Clip (filled rect clipped to circle)", newLine: true);
        doc.Ln(2);

        doc.BeginClipCircle(55, 125, 20);

        // Draw a large filled rectangle -- only the part inside the circle is visible
        doc.SetFillColor(0, 100, 200);
        doc.Rect(15, 95, 80, 60, DrawStyle.Fill);

        // Draw a grid of lines
        doc.SetDrawColor(255, 255, 255);
        for (int i = 0; i < 10; i++)
        {
            doc.Line(15, 100 + i * 6, 95, 100 + i * 6);
            doc.Line(20 + i * 8, 95, 20 + i * 8, 155);
        }

        doc.EndClip();

        // ── Section 3: Clipped gradient ───────────────────────────────────
        doc.SetXY(15, 155);
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "Gradient inside circular clip", newLine: true);
        doc.Ln(2);

        doc.BeginClipCircle(55, 190, 22);
        doc.LinearGradient(25, 160, 60, 60, 255, 0, 0, 0, 0, 255);
        doc.EndClip();

        var outputPath = Path.Combine(AppContext.BaseDirectory, "clipping_paths.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
