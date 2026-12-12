// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Reader;
using TrinePDF.TextExtraction;

namespace TrinePDF.Examples;

/// <summary>
/// Reads the text inside chosen rectangles of a page: the invoice number from the top right corner and the total
/// from the bottom, without parsing the rest of the page. Useful for documents that always have the same layout.
/// </summary>
public static class RegionTextExample
{
    public static void Run()
    {
        Console.WriteLine("=== Text From a Region of the Page ===");

        byte[] pdf = CreateInvoice();
        var reader = PdfReader.Open(pdf);

        // Regions are in points (1/72 inch) from the bottom left corner of the page: x, y, width, height.
        // An A4 page is 595 x 842 points.
        var topRight = new PdfRegion(350, 742, 245, 100);
        var totalLine = new PdfRegion(0, 55, 595, 45);

        string invoiceNumber = reader.ExtractTextFromRegion(0, topRight).Trim();
        string total = reader.ExtractTextFromRegion(0, totalLine).Trim();

        Console.WriteLine($"  Top right corner: \"{invoiceNumber}\"");
        Console.WriteLine($"  Total line:       \"{total}\"");

        // The same region as positioned pieces, for when you need to know where each piece sits.
        foreach (var segment in reader.ExtractTextSegmentsFromRegion(0, topRight))
            Console.WriteLine($"  [{segment.X:F0},{segment.Y:F0}] \"{segment.Text}\" ({segment.FontSize:F0}pt)");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "region_text.pdf");
        File.WriteAllBytes(outputPath, pdf);
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    private static byte[] CreateInvoice()
    {
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetXY(130, 15);
        doc.Cell(65, 8, "Invoice INV-2026-0042", align: TextAlign.Right);

        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetXY(15, 40);
        doc.Cell(0, 12, "Northwind Traders", newLine: true);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Cell(0, 7, "Consulting, 12 hours at 950.00", newLine: true);
        doc.Cell(0, 7, "Travel", newLine: true);
        doc.Cell(0, 7, "Thank you for your business.", newLine: true);

        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetXY(15, 270);
        doc.Cell(0, 8, "Total due: 12 150.00");

        return doc.ToByteArray();
    }
}
