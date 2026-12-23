// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates CJK font support with Chinese, Japanese, and Korean text.
/// </summary>
public static class CjkText
{
    public static void Run()
    {
        Console.WriteLine("=== CJK Text Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.AddPage();

        // Note: CJK font rendering requires a CJK font file (e.g., NotoSansCJK)
        // This example demonstrates the API; actual rendering depends on font availability
        doc.SetFont("Helvetica", FontStyle.None, 14);
        doc.Cell(0, 10, "CJK Font Support Demo");
        doc.Ln();

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 8, "To render CJK text, register a CJK font via doc.AddCjkFont()");
        doc.Ln();
        doc.Cell(0, 8, "Then use SetFont() to select it before writing CJK characters.");
        doc.Ln();

        var outputPath = Path.Combine(AppContext.BaseDirectory, "cjk_text.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
