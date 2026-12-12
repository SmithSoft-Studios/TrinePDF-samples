// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Reader;

namespace TrinePDF.Examples;

/// <summary>
/// Saves the same document in four formats: an ordinary PDF and the three PDF/A archive levels. PDF/A files embed
/// their fonts, carry XMP metadata and a colour profile, so they are larger and open the same way years from now.
/// The built-in checks are a first pass: validate archive files with veraPDF before you rely on them.
/// </summary>
public static class PdfFormatsExample
{
    public static void Run()
    {
        Console.WriteLine("=== One Document, Four PDF Formats ===");

        Save("formats_plain.pdf", "PDF", null);
        Save("formats_pdfa1b.pdf", "PDF/A-1b", PdfAConformanceLevel.PdfA1b);
        Save("formats_pdfa2b.pdf", "PDF/A-2b", PdfAConformanceLevel.PdfA2b);
        Save("formats_pdfa3b.pdf", "PDF/A-3b", PdfAConformanceLevel.PdfA3b);

        Console.WriteLine($"  Saved to: {AppContext.BaseDirectory}");
    }

    private static void Save(string fileName, string label, PdfAConformanceLevel? level)
    {
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Quarterly report";
        doc.Author = "TrinePDF";
        if (level is not null)
            doc.SetPdfAMode(level.Value);

        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "Quarterly report", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Cell(0, 8, $"This copy was saved as {label}.", newLine: true);

        byte[] pdf = doc.ToByteArray();
        File.WriteAllBytes(Path.Combine(AppContext.BaseDirectory, fileName), pdf);

        Console.WriteLine($"  {label,-9} PDF version {PdfReader.Open(pdf).Version}, {pdf.Length,7:N0} bytes  {fileName}");
    }
}
