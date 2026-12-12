// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Drawing;

namespace TrinePDF.Examples;

/// <summary>
/// Three full-page pieces of generative art, each from a fixed seed so every run draws the same pictures:
/// layered spirograph curves blended with transparency, Truchet tiles of quarter circles, and packed circles
/// shaded with radial gradients. Change <see cref="Seed"/> for new pictures.
/// </summary>
public static class GenerativeArtExample
{
    public const int Seed = 2026;

    // A4 portrait, in millimetres. XGraphics positions are in the document's unit from the top left corner; pen
    // widths are in points.
    private const double W = 210, H = 297;

    public static void Run()
    {
        Console.WriteLine("=== Generative Art ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Generative art";
        doc.SetAutoPageBreak(false);

        Spirograph(doc, new Random(Seed));
        Truchet(doc, new Random(Seed + 1));
        CirclePacking(doc, new Random(Seed + 2));

        var outputPath = Path.Combine(AppContext.BaseDirectory, "generative_art.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  3 pages, seed {Seed}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    // Layered hypotrochoids in shifting hues, stroked with transparency and the Screen blend mode so that
    // overlapping curves glow, on a deep blue radial background.
    private static void Spirograph(PdfDocument doc, Random random)
    {
        doc.AddPage();
        doc.SetFillColor(6, 8, 22);
        doc.Rect(0, 0, W, H, DrawStyle.Fill);
        doc.RadialGradient(W / 2, 140, 150, [new GradientStop(0, 30, 36, 86), new GradientStop(1, 6, 8, 22)]);

        var gfx = doc.CreateGraphics();
        double cx = W / 2, cy = 140;
        double baseHue = random.NextDouble() * 360;
        doc.SetAlpha(0.75, BlendMode.Screen);
        for (int layer = 0; layer < 7; layer++)
        {
            int outer = random.Next(70, 110);
            int inner = random.Next(17, outer - 15);
            double arm = random.Next(15, inner + 25);
            double radius = 88 - layer * 7;
            var colour = Hsv(baseHue + layer * 32, 0.65, 1);
            gfx.DrawPath(new XPen(colour, 0.35) { LineJoin = XLineJoin.Round },
                Hypotrochoid(cx, cy, radius, outer, inner, arm, random.NextDouble() * Math.PI));
        }
        doc.SetAlpha(1);

        Caption(doc, "Spirograph", "Seven hypotrochoids, blended with Screen", light: true);
    }

    private static XGraphicsPath Hypotrochoid(double cx, double cy, double radius, int outer, int inner, double arm,
        double rotation)
    {
        int turns = inner / Gcd(outer, inner);
        int steps = Math.Min(240 * turns, 12000);
        double scale = radius / (outer - inner + arm);
        double k = (double)(outer - inner) / inner;
        var path = new XGraphicsPath();
        for (int i = 0; i <= steps; i++)
        {
            double t = 2 * Math.PI * turns * i / steps;
            double x = (outer - inner) * Math.Cos(t) + arm * Math.Cos(k * t);
            double y = (outer - inner) * Math.Sin(t) - arm * Math.Sin(k * t);
            double rx = x * Math.Cos(rotation) - y * Math.Sin(rotation);
            double ry = x * Math.Sin(rotation) + y * Math.Cos(rotation);
            if (i == 0)
                path.MoveTo(cx + rx * scale, cy + ry * scale);
            else
                path.LineTo(cx + rx * scale, cy + ry * scale);
        }
        return path;
    }

    // Square tiles, each holding two quarter circles joining the midpoints of its sides. Turned at random, the
    // tiles join up into long winding paths. The colour drifts across the page.
    private static void Truchet(PdfDocument doc, Random random)
    {
        doc.AddPage();
        doc.SetFillColor(250, 246, 238);
        doc.Rect(0, 0, W, H, DrawStyle.Fill);

        var gfx = doc.CreateGraphics();
        const double tile = 10; // mm
        const double top = 14, left = 5;
        int cols = (int)((W - 2 * left) / tile), rows = (int)((H - top - 34) / tile);
        double s = tile;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                double x = left + col * tile, y = top + row * tile;
                double mix = (double)(row + col) / (rows + cols);
                var pen = new XPen(Hsv(190 + 150 * mix, 0.7, 0.75), 3.2) { LineCap = XLineCap.Round };
                if (random.Next(2) == 0)
                {
                    gfx.DrawPath(pen, QuarterArc(x, y, s / 2, 0));          // corner at top left
                    gfx.DrawPath(pen, QuarterArc(x + s, y + s, s / 2, 2));  // corner at bottom right
                }
                else
                {
                    gfx.DrawPath(pen, QuarterArc(x + s, y, s / 2, 1));      // corner at top right
                    gfx.DrawPath(pen, QuarterArc(x, y + s, s / 2, 3));      // corner at bottom left
                }
            }
        }

        Caption(doc, "Truchet tiles", $"{rows * cols} tiles, each turned one of two ways", light: false);
    }

    // A quarter circle of radius r around a tile corner, as one Bézier curve (0.5523 is the usual circle constant).
    // quadrant: 0 = corner top left, 1 = top right, 2 = bottom right, 3 = bottom left.
    private static XGraphicsPath QuarterArc(double cx, double cy, double r, int quadrant)
    {
        double k = 0.5523 * r;
        (double sx, double sy) = quadrant switch { 0 => (1.0, 1.0), 1 => (-1.0, 1.0), 2 => (-1.0, -1.0), _ => (1.0, -1.0) };
        return new XGraphicsPath()
            .MoveTo(cx + sx * r, cy)
            .CurveTo(cx + sx * r, cy + sy * k, cx + sx * k, cy + sy * r, cx, cy + sy * r);
    }

    // Circles placed largest first wherever they fit without touching another, each shaded with a radial
    // gradient from a light centre, so the page fills with bubbles.
    private static void CirclePacking(PdfDocument doc, Random random)
    {
        doc.AddPage();
        doc.SetFillColor(14, 20, 34);
        doc.Rect(0, 0, W, H, DrawStyle.Fill);

        const double top = 14, bottom = H - 34, left = 6, right = W - 6;
        var circles = new List<(double X, double Y, double R)>();
        double[] sizes = [34, 24, 17, 12, 8, 5.5, 3.8, 2.6];
        foreach (double size in sizes)
        {
            int placed = 0;
            for (int attempt = 0; attempt < 4000 && placed < 140; attempt++)
            {
                double r = size * (0.8 + random.NextDouble() * 0.4);
                double x = left + r + random.NextDouble() * (right - left - 2 * r);
                double y = top + r + random.NextDouble() * (bottom - top - 2 * r);
                if (circles.All(c => Math.Sqrt((c.X - x) * (c.X - x) + (c.Y - y) * (c.Y - y)) > c.R + r + 1.2))
                {
                    circles.Add((x, y, r));
                    placed++;
                }
            }
        }

        foreach (var (x, y, r) in circles)
        {
            double hue = 160 + 200 * (y - top) / (bottom - top) + random.Next(-15, 15);
            var (lr, lg, lb) = HsvToRgb(hue, 0.30, 1);
            var (dr, dg, db) = HsvToRgb(hue, 0.85, 0.50);
            // Clip to the circle, then paint a larger gradient whose centre is up and to the left: the highlight
            // sits off-centre, like light falling on a sphere.
            doc.BeginClipCircle(x, y, r);
            doc.RadialGradient(x - r * 0.35, y - r * 0.35, r * 1.5,
                [new GradientStop(0, lr, lg, lb), new GradientStop(0.7, dr, dg, db), new GradientStop(1, dr / 2, dg / 2, db / 2)]);
            doc.EndClip();
        }

        Caption(doc, "Circle packing", $"{circles.Count} circles, largest first", light: true);
    }

    // The title near the bottom left; the bottom edge and the bottom right corner are left clear.
    private static void Caption(PdfDocument doc, string title, string detail, bool light)
    {
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        if (light) doc.SetTextColor(235, 238, 250); else doc.SetTextColor(30, 40, 60);
        doc.SetXY(8, H - 30);
        doc.Cell(120, 6, title);
        doc.SetFont("Helvetica", FontStyle.None, 8.5);
        if (light) doc.SetTextColor(150, 160, 190); else doc.SetTextColor(110, 110, 120);
        doc.SetXY(8, H - 24);
        doc.Cell(150, 5, $"{detail}. Seed {Seed}.");
    }

    private static int Gcd(int a, int b) => b == 0 ? a : Gcd(b, a % b);

    private static PdfColor Hsv(double hue, double saturation, double value)
    {
        var (r, g, b) = HsvToRgb(hue, saturation, value);
        return PdfColor.RGB(r, g, b);
    }

    private static (int R, int G, int B) HsvToRgb(double hue, double saturation, double value)
    {
        hue = ((hue % 360) + 360) % 360;
        double c = value * saturation, x = c * (1 - Math.Abs(hue / 60 % 2 - 1)), m = value - c;
        var (r, g, b) = hue switch
        {
            < 60 => (c, x, 0.0),
            < 120 => (x, c, 0.0),
            < 180 => (0.0, c, x),
            < 240 => (0.0, x, c),
            < 300 => (x, 0.0, c),
            _ => (c, 0.0, x),
        };
        return ((int)Math.Round((r + m) * 255), (int)Math.Round((g + m) * 255), (int)Math.Round((b + m) * 255));
    }
}
