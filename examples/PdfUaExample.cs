// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates PDF/UA accessible document creation with structure tagging and alt text.
/// </summary>
public static class PdfUaExample
{
    public static void Run()
    {
        Console.WriteLine("=== PDF/UA Accessibility Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);

        // Combined A2b/UA1 setup uses the existing embedded standard-font substitution.
        // This is a tagging example, not independent conformance certification.
        doc.SetPdfAMode(PdfAConformanceLevel.PdfA2b);
        doc.SetPdfUaMode(PdfUaConformanceLevel.Ua1);
        doc.SetLanguage("en-US");
        doc.Title = "Accessible Report";
        doc.Author = "Accessibility Team";

        doc.AddPage();

        // Tagged heading
        using (doc.BeginStructureElement("H1"))
        {
            doc.SetFont("Helvetica", FontStyle.Bold, 18);
            doc.Cell(0, 10, "Accessible Report", newLine: true, align: TextAlign.Center);
        }

        doc.Ln(5);

        // Tagged paragraph
        using (doc.BeginStructureElement("P"))
        {
            doc.SetFont("Helvetica", FontStyle.None, 12);
            doc.MultiCell(0, 6, "This document demonstrates PDF/UA-1 tagging support " +
                "with structure tagging, alternative text for figures, " +
                "and document language metadata.");
        }

        doc.Ln(5);

        // Tagged sub-heading
        using (doc.BeginStructureElement("H2"))
        {
            doc.SetFont("Helvetica", FontStyle.Bold, 14);
            doc.Cell(0, 8, "Key Points", newLine: true);
        }

        // Tagged list items
        string[] points = [
            "All content is tagged with structure elements",
            "Figures include alt text descriptions",
            "Document language is set to en-US",
            "Title is provided for window title display"
        ];

        foreach (var point in points)
        {
            using (doc.BeginStructureElement("P"))
            {
                doc.SetFont("Helvetica", FontStyle.None, 11);
                doc.Cell(0, 6, $"  - {point}", newLine: true);
            }
        }

        var outputPath = Path.Combine(AppContext.BaseDirectory, "pdfua_example.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Generated {doc.Pages.Count} page(s)");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
