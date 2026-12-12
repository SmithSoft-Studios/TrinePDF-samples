// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using SkiaSharp;
using TrinePDF.Core;
using TrinePDF.Optimization;

namespace TrinePDF.Examples;

/// <summary>
/// Makes an existing PDF smaller. The input holds a photo with far more pixels than its size on the page needs, as
/// scans and camera pictures usually do. Lossless changes nothing you can see; Balanced and Aggressive also
/// recompress and downsample images, so they save more and lose some picture detail.
/// </summary>
public static class OptimizeExample
{
    public static void Run()
    {
        Console.WriteLine("=== Make a PDF Smaller ===");

        byte[] original = CreatePdfWithLargePhoto();
        Save("optimize_original.pdf", original);
        Console.WriteLine($"  Original    {original.Length,9:N0} bytes");

        (string Name, OptimizationProfile Profile)[] profiles =
        [
            ("Lossless", OptimizationProfile.Lossless),
            ("Balanced", OptimizationProfile.Balanced),
            ("Aggressive", OptimizationProfile.Aggressive),
        ];
        foreach (var (name, profile) in profiles)
        {
            var (optimized, result) = PdfOptimizer.Optimize(original, profile);
            Save($"optimize_{name.ToLowerInvariant()}.pdf", optimized);
            Console.WriteLine($"  {name,-11} {optimized.Length,9:N0} bytes  {result.SavingsPercentage,5:F1}% smaller, " +
                              $"{result.ImagesProcessed} image(s) recompressed");
        }

        Console.WriteLine($"  Saved to: {AppContext.BaseDirectory}");
    }

    private static void Save(string fileName, byte[] pdf) =>
        File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory, fileName), pdf);

    private static byte[] CreatePdfWithLargePhoto()
    {
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "A report with a large photo", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Cell(0, 8, "The picture below is 2400 x 1600 pixels, shown 90 mm wide.", newLine: true);

        doc.Image(CreatePhoto(2400, 1600), ImageFormat.JPEG, 15, 40, 90, 60);
        return doc.ToByteArray();
    }

    /// <summary>A picture with smooth colour and fine detail, standing in for a camera photo.</summary>
    private static byte[] CreatePhoto(int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            using var sky = new SKPaint
            {
                Shader = SKShader.CreateLinearGradient(new SKPoint(0, 0), new SKPoint(0, height),
                    [new SKColor(30, 90, 190), new SKColor(250, 200, 120)], SKShaderTileMode.Clamp),
            };
            canvas.DrawRect(0, 0, width, height, sky);

            var random = new Random(42);
            using var dot = new SKPaint { IsAntialias = true };
            for (int i = 0; i < 6000; i++)
            {
                dot.Color = new SKColor((byte)random.Next(256), (byte)random.Next(256), (byte)random.Next(256), 90);
                canvas.DrawCircle(random.Next(width), random.Next(height), random.Next(2, 14), dot);
            }
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 95);
        return data.ToArray();
    }
}
