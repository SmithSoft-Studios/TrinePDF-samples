// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates named spot colors (Separation color space) in TrinePDF.
/// Registers spot colors with CMYK fallback values and applies them to shapes.
/// Also shows using CMYK fallback values for text rendering.
/// </summary>
public static class SpotColorsExample
{
    public static void Run()
    {
        Console.WriteLine("=== Spot Colors Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Spot Colors Demo";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // Title
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Spot Colors (Separation)", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        // Register named spot colors with CMYK fallback values
        // These define custom ink channels used in professional printing
        doc.AddSpotColor("PANTONE 286 C", 1.0, 0.66, 0.0, 0.02);   // Blue
        doc.AddSpotColor("PANTONE 485 C", 0.0, 0.95, 1.0, 0.0);    // Red
        doc.AddSpotColor("PANTONE 362 C", 0.75, 0.0, 1.0, 0.17);   // Green
        doc.AddSpotColor("PANTONE 116 C", 0.0, 0.16, 1.0, 0.0);    // Yellow
        doc.AddSpotColor("PANTONE 2685 C", 0.80, 0.95, 0.0, 0.0);  // Purple

        Console.WriteLine("  Registered 5 spot colors with CMYK fallbacks");

        // Section: Spot color text (using RGB approximations of the CMYK fallbacks)
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 8, "Text with Spot Color Tones:", newLine: true);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.Bold, 16);

        // Text rendered using actual spot color Separation channels
        doc.SetTextSpotColor("PANTONE 286 C", 1.0);
        doc.Cell(0, 10, "PANTONE 286 C - Corporate Blue (100%)", newLine: true);

        doc.SetTextSpotColor("PANTONE 485 C", 1.0);
        doc.Cell(0, 10, "PANTONE 485 C - Vibrant Red (100%)", newLine: true);

        doc.SetTextSpotColor("PANTONE 362 C", 1.0);
        doc.Cell(0, 10, "PANTONE 362 C - Fresh Green (100%)", newLine: true);

        doc.SetTextSpotColor("PANTONE 116 C", 1.0);
        doc.Cell(0, 10, "PANTONE 116 C - Bright Yellow (100%)", newLine: true);

        doc.SetTextSpotColor("PANTONE 2685 C", 1.0);
        doc.Cell(0, 10, "PANTONE 2685 C - Deep Purple (100%)", newLine: true);

        doc.Ln(10);

        // Section: Filled shapes using actual spot color separation channels
        // SetFillSpotColor writes directly to the content stream's fill color space
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 8, "Filled Shapes with Spot Colors:", newLine: true);
        doc.Ln(5);

        double startY = doc.GetY();
        string[] names = ["PANTONE 286 C", "PANTONE 485 C", "PANTONE 362 C", "PANTONE 116 C", "PANTONE 2685 C"];

        for (int i = 0; i < names.Length; i++)
        {
            double x = 15 + i * 35;
            doc.SetFillSpotColor(names[i], 1.0);
            doc.SetDrawColor(0, 0, 0);
            doc.Rect(x, startY, 30, 20, DrawStyle.StrokeAndFill);
        }

        doc.SetY(startY + 25);

        // Labels under shapes
        doc.SetFont("Helvetica", FontStyle.None, 8);
        doc.SetTextColor(60, 60, 60);
        string[] shortNames = ["286 C", "485 C", "362 C", "116 C", "2685 C"];
        for (int i = 0; i < shortNames.Length; i++)
        {
            double x = 15 + i * 35;
            doc.SetXY(x, doc.GetY());
            doc.Cell(30, 5, shortNames[i], align: TextAlign.Center);
        }
        doc.Ln(10);

        // Section: Tint variations with shapes
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 8, "Tint Variations (PANTONE 286 C):", newLine: true);
        doc.Ln(5);

        double tintY = doc.GetY();
        double[] tints = [1.0, 0.75, 0.50, 0.25, 0.10];
        for (int i = 0; i < tints.Length; i++)
        {
            double x = 15 + i * 35;
            doc.SetFillSpotColor("PANTONE 286 C", tints[i]);
            doc.SetDrawColor(0, 0, 0);
            doc.Rect(x, tintY, 30, 20, DrawStyle.StrokeAndFill);
        }

        doc.SetY(tintY + 25);
        doc.SetFont("Helvetica", FontStyle.None, 8);
        doc.SetTextColor(60, 60, 60);
        for (int i = 0; i < tints.Length; i++)
        {
            double x = 15 + i * 35;
            doc.SetXY(x, doc.GetY());
            doc.Cell(30, 5, $"{tints[i] * 100:F0}%", align: TextAlign.Center);
        }

        var outputPath = Path.Combine(AppContext.BaseDirectory, "spot_colors_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
        Console.WriteLine("  Done.");
    }
}
