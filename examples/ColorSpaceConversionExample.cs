// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Optimization;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates color space conversion using PdfOptimizer.ConvertColorSpace().
/// Creates a colorful PDF, converts it to Grayscale, and reports before/after sizes
/// along with the OptimizationResult metrics.
/// </summary>
public static class ColorSpaceConversionExample
{
    public static void Run()
    {
        Console.WriteLine("=== Color Space Conversion Example ===");

        string tempDir = Path.Combine(Path.GetTempPath(), "TrinePDF_ColorSpaceConversion");
        Directory.CreateDirectory(tempDir);

        string inputPath = Path.Combine(tempDir, "color_input.pdf");
        string grayscalePath = Path.Combine(tempDir, "grayscale_output.pdf");

        try
        {
            // Step 1: Create a colorful sample PDF
            CreateColorfulPdf(inputPath);
            long originalSize = new FileInfo(inputPath).Length;
            Console.WriteLine($"  Created colorful PDF: {originalSize:N0} bytes");
            Console.WriteLine();

            // Step 2: Convert to Grayscale using PdfOptimizer.ConvertColorSpace()
            Console.WriteLine("  Converting to Grayscale...");
            OptimizationResult result = PdfOptimizer.ConvertColorSpace(
                inputPath, grayscalePath, TargetColorSpace.Grayscale);

            long convertedSize = new FileInfo(grayscalePath).Length;

            Console.WriteLine($"  Conversion complete!");
            Console.WriteLine();
            Console.WriteLine($"  Results:");
            Console.WriteLine($"    Original size:     {result.OriginalSize:N0} bytes");
            Console.WriteLine($"    Converted size:    {result.OptimizedSize:N0} bytes");
            Console.WriteLine($"    Savings:           {result.SavingsPercentage:F1}%");
            Console.WriteLine($"    Image savings:     {result.ImageSavings:N0} bytes ({result.ImagesProcessed} images)");
            Console.WriteLine($"    Stream savings:    {result.StreamSavings:N0} bytes");
            Console.WriteLine();
            Console.WriteLine($"  Output file size:    {convertedSize:N0} bytes");
            Console.WriteLine($"  Target color space:  Grayscale");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Error during conversion: {ex.Message}");
        }
        finally
        {
            // Clean up temp files
            try
            {
                if (Directory.Exists(tempDir))
                    Directory.Delete(tempDir, recursive: true);
            }
            catch
            {
                // Best-effort cleanup; ignore failures
            }
        }

        Console.WriteLine("  Done.");
    }

    private static void CreateColorfulPdf(string outputPath)
    {
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Color Space Conversion Test";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.SetAutoPageBreak(true, 25);
        doc.AddPage();

        // Title
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Color Space Conversion Test", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // Colorful text
        doc.SetFont("Helvetica", FontStyle.Bold, 14);

        doc.SetTextColor(255, 0, 0);
        doc.Cell(0, 8, "Red text - will become dark gray", newLine: true);

        doc.SetTextColor(0, 128, 0);
        doc.Cell(0, 8, "Green text - will become medium gray", newLine: true);

        doc.SetTextColor(0, 0, 255);
        doc.Cell(0, 8, "Blue text - will become dark gray", newLine: true);

        doc.SetTextColor(255, 165, 0);
        doc.Cell(0, 8, "Orange text - will become light gray", newLine: true);

        doc.SetTextColor(128, 0, 128);
        doc.Cell(0, 8, "Purple text - will become medium gray", newLine: true);

        doc.Ln(10);

        // Colorful filled rectangles
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 8, "Colored shapes (will become grayscale):", newLine: true);
        doc.Ln(5);

        double y = doc.GetY();
        (int r, int g, int b)[] colors =
        [
            (255, 0, 0),     // Red
            (0, 200, 0),     // Green
            (0, 0, 255),     // Blue
            (255, 200, 0),   // Yellow
            (128, 0, 128),   // Purple
            (0, 200, 200),   // Cyan
        ];

        for (int i = 0; i < colors.Length; i++)
        {
            var (r, g, b) = colors[i];
            doc.SetFillColor(r, g, b);
            doc.SetDrawColor(0, 0, 0);
            doc.Rect(15 + i * 28, y, 25, 25, DrawStyle.StrokeAndFill);
        }

        doc.SetY(y + 30);
        doc.Ln(5);

        // Colorful circles
        for (int i = 0; i < 4; i++)
        {
            doc.SetFillColor(50 * i, 150, 255 - 50 * i);
            doc.SetDrawColor(0, 0, 0);
            doc.Circle(30 + i * 40, doc.GetY() + 15, 12, DrawStyle.StrokeAndFill);
        }

        doc.Save(outputPath);
    }
}
