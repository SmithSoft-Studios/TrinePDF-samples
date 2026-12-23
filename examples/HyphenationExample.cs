// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates automatic hyphenation in narrow columns using the Liang-Knuth algorithm.
/// Renders a side-by-side comparison of the same text with and without hyphenation.
/// </summary>
public static class HyphenationExample
{
    public static void Run()
    {
        Console.WriteLine("=== Hyphenation Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Hyphenation Example";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.SetAutoPageBreak(true, 25);
        doc.AddPage();

        // Title
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Hyphenation Example", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(80, 80, 80);
        doc.Cell(0, 6, "Side-by-side comparison of text layout in a 40mm column width.", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        const string longText =
            "The internationalization of telecommunication infrastructure requires a " +
            "comprehensive understanding of electromagnetic compatibility. Standardization " +
            "organizations have established characterization benchmarks for interoperability " +
            "across interconnected microprocessor architectures. Professionalization of " +
            "interdisciplinary collaboration enables transformational improvements in " +
            "nanotechnology and biotechnology applications.";

        const double columnWidth = 40;
        const double lineHeight = 5;
        const double columnGap = 15;

        double leftColumnX = 15;
        double rightColumnX = leftColumnX + columnWidth + columnGap;
        double startY = doc.GetY();

        // Column headers
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(0, 51, 102);

        doc.SetXY(leftColumnX, startY);
        doc.Cell(columnWidth, 7, "Without Hyphenation", newLine: false, align: TextAlign.Center);
        doc.SetXY(rightColumnX, startY);
        doc.Cell(columnWidth, 7, "With Hyphenation", newLine: false, align: TextAlign.Center);
        startY += 9;

        // Draw separator lines under headers
        doc.SetDrawColor(0, 51, 102);
        doc.SetLineWidth(0.3);
        doc.Line(leftColumnX, startY, leftColumnX + columnWidth, startY);
        doc.Line(rightColumnX, startY, rightColumnX + columnWidth, startY);
        startY += 3;

        // Left column: without hyphenation
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);
        doc.SetXY(leftColumnX, startY);
        doc.MultiCell(columnWidth, lineHeight, longText);

        double leftEndY = doc.GetY();

        // Right column: with hyphenation (language: "en")
        doc.SetXY(rightColumnX, startY);
        doc.MultiCell(columnWidth, lineHeight, longText, hyphenationLanguage: "en");

        double rightEndY = doc.GetY();

        // Draw light border rectangles around both columns
        doc.SetDrawColor(180, 180, 180);
        doc.SetLineWidth(0.2);
        double maxEndY = Math.Max(leftEndY, rightEndY);
        doc.Rect(leftColumnX, startY, columnWidth, maxEndY - startY, DrawStyle.Stroke);
        doc.Rect(rightColumnX, startY, columnWidth, maxEndY - startY, DrawStyle.Stroke);

        // Move below both columns
        doc.SetY(maxEndY + 10);

        // Explanation
        doc.SetFont("Helvetica", FontStyle.Italic, 9);
        doc.SetTextColor(100, 100, 100);
        doc.MultiCell(0, 5,
            "Note: The right column uses English hyphenation (Liang-Knuth algorithm) to break " +
            "long words like \"internationalization\" and \"telecommunication\" at syllable " +
            "boundaries, resulting in more even line lengths and better text density.");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "hyphenation_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
