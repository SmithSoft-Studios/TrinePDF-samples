// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Drawing;

namespace TrinePDF.Examples;

/// <summary>
/// A certificate of achievement on a landscape page: a gold gradient frame, guilloche rosettes drawn as curves, a
/// faint watermark, letter-spaced titles, a seal with text set around a circle, ribbons and a drawn signature.
/// Everything is vector drawing and the 14 standard fonts, so the file is small and prints sharply at any size.
/// </summary>
public static class CertificateExample
{
    // XGraphics positions are in the document's unit (millimetres here) from the top left corner; pen widths are
    // in points.

    private static readonly PdfColor Navy = PdfColor.RGB(24, 45, 84);
    private static readonly PdfColor Gold = PdfColor.RGB(166, 124, 46);

    public static void Run()
    {
        Console.WriteLine("=== Certificate ===");

        using var doc = new PdfDocument(PageOrientation.Landscape, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Certificate of Achievement";
        doc.SetAutoPageBreak(false);
        doc.AddPage();
        var gfx = doc.CreateGraphics();

        // Paper, then a gold frame: a gradient rectangle with the paper drawn again inside it.
        doc.SetFillColor(253, 250, 242);
        doc.Rect(0, 0, 297, 210, DrawStyle.Fill);
        doc.LinearGradient(12, 12, 273, 186,
            [new GradientStop(0, 150, 108, 36), new GradientStop(0.25, 236, 208, 128), new GradientStop(0.5, 166, 124, 46),
             new GradientStop(0.75, 240, 216, 140), new GradientStop(1, 150, 108, 36)], angleDegrees: 35);
        doc.SetFillColor(253, 250, 242);
        doc.Rect(17, 17, 263, 176, DrawStyle.Fill);
        doc.SetDrawColor(24, 45, 84);
        doc.SetLineWidth(0.35);
        doc.Rect(20, 20, 257, 170, DrawStyle.Stroke);
        doc.SetDrawColor(166, 124, 46);
        doc.SetLineWidth(0.2);
        doc.Rect(21.5, 21.5, 254, 167, DrawStyle.Stroke);

        // A large, faint rosette behind the text, and a small one in each corner.
        doc.SetAlpha(0.10);
        Rosette(gfx, 148.5, 105, 72, 96, 35, 61, Gold, 0.5);
        doc.SetAlpha(0.85);
        foreach (var (x, y) in new[] { (32.0, 32.0), (265.0, 32.0), (32.0, 178.0), (265.0, 178.0) })
            Rosette(gfx, x, y, 9, 60, 23, 30, Gold, 0.35);
        doc.SetAlpha(1);

        // Titles.
        Centred(doc, 31, "Times-Roman", FontStyle.Bold, 44, Navy, "CERTIFICATE", spacing: 2.2);
        Centred(doc, 51, "Helvetica", FontStyle.Bold, 13, Gold, "OF ACHIEVEMENT", spacing: 3);
        Ornament(doc, 148.5, 62);
        Centred(doc, 69, "Times-Roman", FontStyle.Italic, 15, PdfColor.RGB(90, 90, 90), "This certificate is proudly presented to");
        Centred(doc, 80, "Times-Roman", FontStyle.Bold | FontStyle.Italic, 38, Navy, "Thandiwe Mokoena");
        doc.SetDrawColor(166, 124, 46);
        doc.SetLineWidth(0.4);
        doc.Line(78, 99, 219, 99);

        doc.SetFont("Times-Roman", FontStyle.None, 13);
        doc.SetTextColor(60, 60, 60);
        doc.SetXY(58.5, 105);
        doc.MultiCell(180, 6.5,
            "for outstanding craftsmanship in building beautiful, accessible documents, " +
            "and for turning pages of data into pages people enjoy reading.", align: TextAlign.Center);

        Seal(doc, 66, 155);

        // Date and signature, each above a line with a caption.
        SignatureLine(doc, 112, 168, 52, "Date");
        doc.SetFont("Times-Roman", FontStyle.None, 13);
        doc.SetTextColor(24, 45, 84);
        doc.SetXY(112, 160);
        doc.Cell(52, 7, "12 December 2026", align: TextAlign.Center);

        SignatureLine(doc, 190, 168, 66, "Alex Morgan, Director of Documents");
        Signature(gfx, 196, 166);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "certificate.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    private static void Centred(PdfDocument doc, double y, string font, FontStyle style, double size, PdfColor colour,
        string text, double spacing = 0)
    {
        doc.SetFont(font, style, size);
        doc.SetTextColor(colour);
        doc.SetCharacterSpacing(spacing);
        doc.SetXY(20, y);
        doc.Cell(257, size * 0.5, text, align: TextAlign.Center);
        doc.SetCharacterSpacing(0);
    }

    // Two short gold lines with a small diamond between them.
    private static void Ornament(PdfDocument doc, double cx, double y)
    {
        doc.SetDrawColor(166, 124, 46);
        doc.SetFillColor(166, 124, 46);
        doc.SetLineWidth(0.3);
        doc.Line(cx - 40, y, cx - 5, y);
        doc.Line(cx + 5, y, cx + 40, y);
        doc.Polygon([cx - 3, y, cx, y - 2, cx + 3, y, cx, y + 2], DrawStyle.Fill);
    }

    // A hypotrochoid: the curve traced by a point on a small wheel rolling inside a larger one, the basis of the
    // guilloche patterns on banknotes and certificates. outer and inner are whole numbers so the curve closes.
    private static void Rosette(XGraphics gfx, double cxMm, double cyMm, double radiusMm, int outer, int inner,
        double arm, PdfColor colour, double widthPt)
    {
        double scale = radiusMm / (outer - inner + arm);
        double cx = cxMm, cy = cyMm;
        int turns = inner / Gcd(outer, inner);
        int steps = 360 * turns;
        var path = new XGraphicsPath();
        for (int i = 0; i <= steps; i++)
        {
            double t = 2 * Math.PI * turns * i / steps;
            double k = (double)(outer - inner) / inner;
            double x = (outer - inner) * Math.Cos(t) + arm * Math.Cos(k * t);
            double y = (outer - inner) * Math.Sin(t) - arm * Math.Sin(k * t);
            if (i == 0)
                path.MoveTo(cx + x * scale, cy + y * scale);
            else
                path.LineTo(cx + x * scale, cy + y * scale);
        }
        gfx.DrawPath(new XPen(colour, widthPt) { LineJoin = XLineJoin.Round }, path);
    }

    private static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

    // A gold seal: a star-edged disc with a radial gradient, text around the rim and ribbons below.
    private static void Seal(PdfDocument doc, double cx, double cy)
    {
        // Ribbons first, so the seal sits on top of them.
        doc.SetFillColor(24, 45, 84);
        doc.Polygon([cx - 10, cy + 8, cx - 3, cy + 10, cx - 9, cy + 33, cx - 13, cy + 28, cx - 18, cy + 30], DrawStyle.Fill);
        doc.Polygon([cx + 10, cy + 8, cx + 3, cy + 10, cx + 9, cy + 33, cx + 13, cy + 28, cx + 18, cy + 30], DrawStyle.Fill);

        const int points = 36;
        var star = new double[points * 4];
        for (int i = 0; i < points * 2; i++)
        {
            double angle = Math.PI * i / points;
            double r = i % 2 == 0 ? 22 : 19.5;
            star[i * 2] = cx + r * Math.Cos(angle);
            star[i * 2 + 1] = cy + r * Math.Sin(angle);
        }
        doc.SetFillColor(150, 108, 36);
        doc.Polygon(star, DrawStyle.Fill);
        doc.RadialGradient(cx, cy, 19,
            [new GradientStop(0, 252, 232, 170), new GradientStop(0.65, 214, 170, 82), new GradientStop(1, 160, 118, 42)]);
        doc.SetDrawColor(255, 255, 255);
        doc.SetLineWidth(0.35);
        doc.Circle(cx, cy, 12.5, DrawStyle.Stroke);
        doc.Circle(cx, cy, 18, DrawStyle.Stroke);

        TextOnCircle(doc, cx, cy, 15.2, "AWARD OF EXCELLENCE  •  TRINEPDF  •  ");

        doc.SetFont("Times-Roman", FontStyle.Bold, 15);
        doc.SetTextColor(24, 45, 84);
        doc.SetXY(cx - 12, cy - 5.5);
        doc.Cell(24, 6, "2026", align: TextAlign.Center);
        doc.SetFont("Helvetica", FontStyle.Bold, 5.5);
        doc.SetXY(cx - 12, cy + 1);
        doc.Cell(24, 4, "WITH DISTINCTION", align: TextAlign.Center);
    }

    // Each character is drawn upright and then rotated about its own centre, so the text follows the circle.
    private static void TextOnCircle(PdfDocument doc, double cx, double cy, double radius, string text)
    {
        doc.SetFont("Helvetica", FontStyle.Bold, 6);
        doc.SetTextColor(255, 255, 255);
        double step = 360.0 / text.Length;
        for (int i = 0; i < text.Length; i++)
        {
            double degrees = i * step;                 // clockwise from the top
            double radians = degrees * Math.PI / 180;
            double x = cx + radius * Math.Sin(radians);
            double y = cy - radius * Math.Cos(radians);
            doc.StartTransform();
            doc.Rotate(-degrees, x, y);
            doc.SetXY(x - 2, y - 1.5);
            doc.Cell(4, 3, text[i].ToString(), align: TextAlign.Center);
            doc.StopTransform();
        }
    }

    private static void SignatureLine(PdfDocument doc, double x, double y, double width, string caption)
    {
        doc.SetDrawColor(24, 45, 84);
        doc.SetLineWidth(0.3);
        doc.Line(x, y, x + width, y);
        doc.SetFont("Helvetica", FontStyle.None, 8.5);
        doc.SetTextColor(110, 110, 110);
        doc.SetXY(x, y + 1.5);
        doc.Cell(width, 4, caption, align: TextAlign.Center);
    }

    // A handwritten-looking signature: a few Bézier curves with a round pen.
    private static void Signature(XGraphics gfx, double xMm, double baselineMm)
    {
        double x = xMm, y = baselineMm;
        const double u = 0.3528; // the curve was designed in points; one point is 0.3528 mm
        var path = new XGraphicsPath()
            .MoveTo(x, y - 4 * u)
            .CurveTo(x + 6 * u, y - 30 * u, x + 18 * u, y - 30 * u, x + 14 * u, y - 6 * u)
            .CurveTo(x + 11 * u, y + 6 * u, x + 4 * u, y + 2 * u, x + 12 * u, y - 8 * u)
            .CurveTo(x + 22 * u, y - 20 * u, x + 30 * u, y - 4 * u, x + 36 * u, y - 8 * u)
            .CurveTo(x + 44 * u, y - 14 * u, x + 46 * u, y - 2 * u, x + 54 * u, y - 9 * u)
            .CurveTo(x + 62 * u, y - 16 * u, x + 64 * u, y - 1 * u, x + 74 * u, y - 8 * u)
            .CurveTo(x + 84 * u, y - 18 * u, x + 92 * u, y - 26 * u, x + 96 * u, y - 14 * u)
            .CurveTo(x + 99 * u, y - 4 * u, x + 104 * u, y - 6 * u, x + 112 * u, y - 10 * u)
            .CurveTo(x + 124 * u, y - 16 * u, x + 140 * u, y - 12 * u, x + 156 * u, y - 18 * u);
        gfx.DrawPath(new XPen(Navy, 1.1) { LineCap = XLineCap.Round, LineJoin = XLineJoin.Round }, path);
    }
}
