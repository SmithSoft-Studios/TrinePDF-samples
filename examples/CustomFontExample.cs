// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Fonts;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates custom TTF font registration and text rendering.
/// Registers an installed TrueType family (regular, bold, italic) and renders text at several sizes.
/// </summary>
public static class CustomFontExample
{
    // Font files to look for, in order: regular, bold, italic. Any TrueType or OpenType family works the same way.
    private static readonly (string Family, string Regular, string Bold, string Italic)[] Candidates =
    [
        ("Roboto", "Roboto-Regular.ttf", "Roboto-Bold.ttf", "Roboto-Italic.ttf"),
        ("DejaVu Sans", "DejaVuSans.ttf", "DejaVuSans-Bold.ttf", "DejaVuSans-Oblique.ttf"),
        ("Liberation Sans", "LiberationSans-Regular.ttf", "LiberationSans-Bold.ttf", "LiberationSans-Italic.ttf"),
        ("Arial", "arial.ttf", "arialbd.ttf", "ariali.ttf"),
        ("Arial", "Arial.ttf", "Arial Bold.ttf", "Arial Italic.ttf"),
        ("Segoe UI", "segoeui.ttf", "segoeuib.ttf", "segoeuii.ttf"),
    ];

    public static void Run()
    {
        Console.WriteLine("=== Custom Font Example ===");

        // Your own fonts: set TRINEPDF_SAMPLE_FONT_DIR to a folder holding one of the families above.
        // Otherwise the installed fonts of this machine are searched.
        var (family, regularPath, boldPath, italicPath) = FindFamily();
        if (regularPath is null)
        {
            Console.WriteLine("  No suitable font found: skipping. Install Roboto, DejaVu Sans or Liberation Sans,");
            Console.WriteLine("  or set TRINEPDF_SAMPLE_FONT_DIR to a folder that holds one of them.");
            return;
        }
        Console.WriteLine($"  Using {family}: {regularPath}");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Custom Font Example";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.SetAutoPageBreak(true, 25);
        doc.AddPage();

        // Title using standard font
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Custom Font Registration Example", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // Register custom fonts
        doc.AddFont(family, regularPath);
        if (boldPath is not null)
            doc.AddFont(family, boldPath, FontStyle.Bold);
        if (italicPath is not null)
            doc.AddFont(family, italicPath, FontStyle.Italic);

        // Section: Regular style
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 8, $"{family} regular", newLine: true);

        doc.SetFont(family, FontStyle.None, 12);
        doc.SetTextColor(30, 30, 30);
        doc.Cell(0, 7, "The quick brown fox jumps over the lazy dog. (12pt)", newLine: true);
        doc.SetFont(family, FontStyle.None, 16);
        doc.Cell(0, 9, "The quick brown fox jumps over the lazy dog. (16pt)", newLine: true);
        doc.SetFont(family, FontStyle.None, 22);
        doc.Cell(0, 12, "The quick brown fox jumps over the lazy dog. (22pt)", newLine: true);
        doc.Ln(5);

        // Section: Bold style
        if (boldPath is not null)
        {
            doc.SetFont("Helvetica", FontStyle.Bold, 14);
            doc.SetTextColor(0, 51, 102);
            doc.Cell(0, 8, $"{family} bold", newLine: true);

            doc.SetFont(family, FontStyle.Bold, 12);
            doc.SetTextColor(30, 30, 30);
            doc.Cell(0, 7, "The quick brown fox jumps over the lazy dog. (12pt Bold)", newLine: true);
            doc.SetFont(family, FontStyle.Bold, 16);
            doc.Cell(0, 9, "The quick brown fox jumps over the lazy dog. (16pt Bold)", newLine: true);
            doc.Ln(5);
        }

        // Section: Italic style
        if (italicPath is not null)
        {
            doc.SetFont("Helvetica", FontStyle.Bold, 14);
            doc.SetTextColor(0, 51, 102);
            doc.Cell(0, 8, $"{family} italic", newLine: true);

            doc.SetFont(family, FontStyle.Italic, 12);
            doc.SetTextColor(30, 30, 30);
            doc.Cell(0, 7, "The quick brown fox jumps over the lazy dog. (12pt Italic)", newLine: true);
            doc.SetFont(family, FontStyle.Italic, 16);
            doc.Cell(0, 9, "The quick brown fox jumps over the lazy dog. (16pt Italic)", newLine: true);
            doc.Ln(5);
        }

        // Section: Mixed styles in one paragraph
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 8, "Mixed Styles", newLine: true);

        doc.SetFont(family, FontStyle.None, 12);
        doc.SetTextColor(30, 30, 30);
        doc.Write(7, "Regular, ");
        if (boldPath is not null)
        {
            doc.SetFont(family, FontStyle.Bold, 12);
            doc.Write(7, "Bold, ");
        }
        if (italicPath is not null)
        {
            doc.SetFont(family, FontStyle.Italic, 12);
            doc.Write(7, "and Italic");
        }
        doc.Ln(7);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "custom_font_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }

    private static (string Family, string? Regular, string? Bold, string? Italic) FindFamily()
    {
        var folders = new List<string>();
        if (Environment.GetEnvironmentVariable("TRINEPDF_SAMPLE_FONT_DIR") is { Length: > 0 } own)
            folders.Add(own);
        folders.AddRange(SystemFontScanner.GetSystemFontDirectories());

        // One pass over each folder, file names compared without regard to case.
        var files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string folder in folders.Where(Directory.Exists))
            foreach (string file in Directory.EnumerateFiles(folder, "*.ttf", SearchOption.AllDirectories))
                files.TryAdd(Path.GetFileName(file), file);

        foreach (var c in Candidates)
            if (files.TryGetValue(c.Regular, out string? regular))
                return (c.Family, regular, files.GetValueOrDefault(c.Bold), files.GetValueOrDefault(c.Italic));
        return ("", null, null, null);
    }
}
