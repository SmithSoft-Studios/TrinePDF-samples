// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates PDF/A compliance mode for archival document generation.
/// </summary>
public static class PdfACompliance
{
    public static void Run()
    {
        Console.WriteLine("=== PDF/A Compliance Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "PDF/A Compliance Demo";
        doc.Author = "TrinePDF";
        doc.Subject = "Demonstrates PDF/A-2b compliance mode";

        doc.SetPdfAMode(PdfAConformanceLevel.PdfA2b);

        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.None, 14);
        doc.Cell(0, 10, "PDF/A-2b Compliant Document", newLine: true);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 8, "This document is generated in PDF/A-2b conformance mode.", newLine: true);
        doc.Cell(0, 8, "All fonts are embedded, XMP metadata is included,", newLine: true);
        doc.Cell(0, 8, "and an sRGB ICC output intent is attached.", newLine: true);
        doc.Ln();
        doc.Cell(0, 8, "PDF/A levels supported: 1b, 2b, 3b", newLine: true);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "pdfa_compliance.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
