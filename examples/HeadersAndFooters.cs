// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates automatic headers and footers on every page.
/// Creates a multi-page document with "Page X of Y" in the footer.
/// </summary>
public static class HeadersAndFooters
{
    public static void Run()
    {
        Console.WriteLine("=== Headers and Footers Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 25, 15);

        // Set header callback — renders on every new page
        doc.SetHeaderCallback((d, pageNumber, totalPages) =>
        {
            d.SetXY(15, 5);
            d.SetFont("Helvetica", FontStyle.Bold, 14);
            d.Cell(0, 10, "TrinePDF — Header/Footer Demo", align: TextAlign.Center);
            d.SetFont("Helvetica", FontStyle.None, 10);
        });

        // Set footer callback — uses {nb} placeholder for total pages
        doc.SetFooterCallback((d, pageNumber, totalPages) =>
        {
            d.SetXY(15, 280);
            d.SetFont("Helvetica", FontStyle.Italic, 8);
            d.Cell(0, 5, $"Page {pageNumber} of {{nb}}", align: TextAlign.Center);
        });

        // Generate content across multiple pages
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.None, 12);

        for (int i = 1; i <= 80; i++)
        {
            doc.Cell(0, 6, $"Line {i}: This is sample content to demonstrate automatic page breaks with headers and footers.", newLine: true);
        }

        var outputPath = Path.Combine(AppContext.BaseDirectory, "headers_footers.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
