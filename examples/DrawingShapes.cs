// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates all drawing primitives.
/// Line, Rect (stroke/fill/both), Circle, Ellipse, Polygon (triangle and pentagon).
/// Each shape is labeled with a Cell text description.
/// </summary>
public static class DrawingShapes
{
    public static void Run()
    {
        Console.WriteLine("=== Drawing Shapes ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Drawing Shapes", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // ── Line ─────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetXY(15, 35);
        doc.Cell(40, 5, "Line", newLine: false);

        doc.SetDrawColor(0, 0, 0);
        doc.SetLineWidth(0.5);
        doc.Line(55, 37, 140, 37);

        // ── Rectangle (stroke only) ─────────────────────────────────────
        doc.SetXY(15, 47);
        doc.Cell(40, 5, "Rect (stroke)", newLine: false);

        doc.SetDrawColor(0, 0, 200);
        doc.Rect(60, 45, 40, 20, DrawStyle.Stroke);

        // ── Rectangle (fill only) ───────────────────────────────────────
        doc.SetXY(15, 72);
        doc.Cell(40, 5, "Rect (fill)", newLine: false);

        doc.SetFillColor(200, 230, 200);
        doc.Rect(60, 70, 40, 20, DrawStyle.Fill);

        // ── Rectangle (stroke and fill) ──────────────────────────────────
        doc.SetXY(15, 97);
        doc.Cell(40, 5, "Rect (both)", newLine: false);

        doc.SetDrawColor(0, 128, 0);
        doc.SetFillColor(220, 255, 220);
        doc.Rect(60, 95, 40, 20, DrawStyle.StrokeAndFill);

        // ── Circle ───────────────────────────────────────────────────────
        doc.SetXY(15, 125);
        doc.Cell(40, 5, "Circle", newLine: false);

        doc.SetDrawColor(200, 0, 0);
        doc.SetFillColor(255, 220, 220);
        doc.Circle(80, 130, 12, DrawStyle.StrokeAndFill);

        // ── Ellipse ──────────────────────────────────────────────────────
        doc.SetXY(15, 152);
        doc.Cell(40, 5, "Ellipse", newLine: false);

        doc.SetDrawColor(128, 0, 128);
        doc.SetFillColor(240, 220, 255);
        doc.Ellipse(80, 157, 25, 12, DrawStyle.StrokeAndFill);

        // ── Polygon: Triangle ────────────────────────────────────────────
        doc.SetXY(15, 178);
        doc.Cell(40, 5, "Triangle", newLine: false);

        doc.SetDrawColor(0, 100, 0);
        doc.SetFillColor(220, 255, 220);
        // Triangle: three vertices (x1,y1, x2,y2, x3,y3)
        doc.Polygon([65, 195, 90, 175, 115, 195], DrawStyle.StrokeAndFill);

        // ── Polygon: Pentagon ────────────────────────────────────────────
        doc.SetXY(15, 205);
        doc.Cell(40, 5, "Pentagon", newLine: false);

        doc.SetDrawColor(0, 0, 128);
        doc.SetFillColor(220, 220, 255);
        // Pentagon: five vertices computed around center (85, 225), radius 15
        double cx = 85, cy = 225, r = 15;
        var pentagonPoints = new double[10];
        for (int i = 0; i < 5; i++)
        {
            // Start from top (-90 degrees) and go clockwise
            double angle = -Math.PI / 2 + (2 * Math.PI * i / 5);
            pentagonPoints[i * 2] = cx + r * Math.Cos(angle);
            pentagonPoints[i * 2 + 1] = cy + r * Math.Sin(angle);
        }
        doc.Polygon(pentagonPoints, DrawStyle.StrokeAndFill);

        // ── Thick line divider at bottom ─────────────────────────────────
        doc.SetDrawColor(0, 0, 0);
        doc.SetLineWidth(1.5);
        doc.Line(15, 250, 195, 250);

        doc.SetFont("Helvetica", FontStyle.Italic, 9);
        doc.SetXY(15, 252);
        doc.Cell(0, 5, "All shapes drawn with TrinePDF drawing primitives", newLine: true, align: TextAlign.Center);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "drawing_shapes.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
