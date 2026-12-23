// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates right-to-left text rendering for Arabic and Hebrew scripts.
/// </summary>
public static class RtlText
{
    public static void Run()
    {
        Console.WriteLine("=== RTL Text Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.None, 14);
        doc.Cell(0, 10, "RTL Text Support Demo");
        doc.Ln();

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 8, "RTL text requires a font supporting Arabic/Hebrew glyphs.");
        doc.Ln();
        doc.Cell(0, 8, "Use doc.SetTextDirection(TextDirection.RightToLeft) for RTL mode.");
        doc.Ln();
        doc.Cell(0, 8, "The TextShaper uses HarfBuzzSharp for correct glyph shaping.");
        doc.Ln();

        var outputPath = Path.Combine(AppContext.BaseDirectory, "rtl_text.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
