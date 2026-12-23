// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Drawing;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates the XGraphics drawing surface with pens, brushes, paths, and transforms.
/// </summary>
/// <remarks>
/// The document is in millimetres, so every XGraphics position and size below (and the matrix translation) is in
/// millimetres on an A4 page (210 x 297 mm). Pen widths, dash lengths and font sizes are always in points.
/// </remarks>
public static class XGraphicsExample
{
    public static void Run()
    {
        Console.WriteLine("=== XGraphics Drawing Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "XGraphics Drawing Example", newLine: true, align: TextAlign.Center);

        var gfx = doc.CreateGraphics();   // positions and sizes in millimetres, like the document

        // ── Basic shapes ───────────────────────────────────────────────
        var blackPen = new XPen(PdfColor.Black, 1.0);              // 1 pt wide
        var bluePen = new XPen(PdfColor.RGB(0, 0, 200), 2.0);      // 2 pt wide
        var redBrush = new XSolidBrush(PdfColor.RGB(255, 100, 100));
        var greenBrush = new XSolidBrush(PdfColor.RGB(100, 200, 100));

        // Line
        gfx.DrawLine(blackPen, 15, 35, 195, 35);

        // Rectangle with fill
        gfx.DrawRectangle(bluePen, redBrush, 15, 45, 80, 35);

        // Ellipse with fill
        gfx.DrawEllipse(blackPen, greenBrush, 115, 45, 80, 35);

        // ── Text ───────────────────────────────────────────────────────
        var font = new XFont("Helvetica", 14, FontStyle.Bold);    // 14 pt
        var textBrush = new XSolidBrush(PdfColor.Black);
        gfx.DrawString("Drawn with XGraphics", font, textBrush, 15, 95);   // baseline at y = 95 mm

        // ── Path ───────────────────────────────────────────────────────
        var pathPen = new XPen(PdfColor.RGB(0, 100, 200), 2.0);
        var path = new XGraphicsPath()
            .MoveTo(30, 135)
            .LineTo(70, 115)
            .CurveTo(90, 105, 110, 155, 130, 135)
            .LineTo(170, 155)
            .CloseFigure();

        gfx.DrawPath(pathPen, path);

        // ── Dashed line ────────────────────────────────────────────────
        var dashPen = new XPen(PdfColor.RGB(200, 0, 0), 2.0)
        {
            DashPattern = [6.0, 3.0],   // 6 pt dash, 3 pt gap
            LineCap = XLineCap.Round
        };
        gfx.DrawLine(dashPen, 15, 175, 195, 175);

        // ── Rotated rectangle ──────────────────────────────────────────
        gfx.Save();
        var matrix = XMatrix.Identity;
        matrix.Translate(105, 215);   // move the origin to the centre of the rectangle, in millimetres
        matrix.Rotate(30);
        gfx.MultiplyTransform(matrix);
        var lightBrush = new XSolidBrush(PdfColor.RGB(200, 220, 255));
        gfx.DrawRectangle(blackPen, lightBrush, -30, -15, 60, 30);
        gfx.Restore();

        var outputPath = Path.Combine(AppContext.BaseDirectory, "xgraphics_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Generated {doc.Pages.Count} page(s)");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
