// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Reader;
using TrinePDF.TextExtraction;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates text extraction from a PDF created in memory.
/// Uses PdfReader.Open() to extract text via ExtractText(), ExtractTextSegments(),
/// and ExtractTextFromRegion() with PdfRegion for coordinate-based extraction.
/// </summary>
public static class TextExtractionExample
{
    public static void Run()
    {
        Console.WriteLine("=== Text Extraction Example ===");

        // Step 1: Create a PDF with text at various positions
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Points, PageSize.A4);
        doc.Title = "Text Extraction Demo";
        doc.SetMargins(40, 40, 40);
        doc.AddPage();

        // Title at the top
        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 24, "Text Extraction Demo", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        // Body text in the upper area
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 16, "This is the first paragraph of body text.", newLine: true);
        doc.Cell(0, 16, "This is the second paragraph of body text.", newLine: true);
        doc.Ln(10);

        // Text positioned in a specific area (left side)
        doc.SetFont("Times-Roman", FontStyle.None, 14);
        doc.SetTextColor(200, 0, 0);
        doc.Cell(200, 18, "Left column content here.", newLine: true);

        // More text lower on the page
        doc.Ln(20);
        doc.SetFont("Courier", FontStyle.None, 10);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 14, "Line A: data_001 | status=active", newLine: true);
        doc.Cell(0, 14, "Line B: data_002 | status=pending", newLine: true);
        doc.Cell(0, 14, "Line C: data_003 | status=complete", newLine: true);

        byte[] pdfBytes = doc.ToByteArray();
        Console.WriteLine($"  Created in-memory PDF: {pdfBytes.Length:N0} bytes");

        // Step 2: Open with PdfReader and extract text
        var reader = PdfReader.Open(pdfBytes);
        Console.WriteLine($"  PDF Version: {reader.Version}");
        Console.WriteLine($"  Page Count: {reader.PageCount}");

        // Extract all text from page 0
        string fullText = reader.ExtractText(0);
        Console.WriteLine($"  Full text from page 1:");
        foreach (string line in fullText.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            Console.WriteLine($"    \"{line.Trim()}\"");
        }
        Console.WriteLine();

        // Extract positioned text segments
        var segments = reader.ExtractTextSegments(0);
        Console.WriteLine($"  Text segments on page 1: {segments.Count}");
        foreach (var seg in segments)
        {
            Console.WriteLine($"    [{seg.X:F0},{seg.Y:F0}] \"{seg.Text}\" (font={seg.FontName}, size={seg.FontSize:F0}pt)");
        }
        Console.WriteLine();

        // Region-based extraction: extract text from the upper portion of the page
        // PDF coordinates: origin at bottom-left, Y increases upward
        // A4 in points is 595 x 842. The upper half is roughly Y=421..842.
        var upperRegion = new PdfRegion(0, 421, 595, 421);
        string upperText = reader.ExtractTextFromRegion(0, upperRegion);
        Console.WriteLine($"  Text in upper half of page (region Y>421):");
        foreach (string line in upperText.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            Console.WriteLine($"    \"{line.Trim()}\"");
        }
        Console.WriteLine();

        // Region-based extraction: extract text from the lower portion
        var lowerRegion = new PdfRegion(0, 0, 595, 421);
        var lowerSegments = reader.ExtractTextSegmentsFromRegion(0, lowerRegion);
        Console.WriteLine($"  Segments in lower half of page: {lowerSegments.Count}");
        foreach (var seg in lowerSegments)
        {
            Console.WriteLine($"    [{seg.X:F0},{seg.Y:F0}] \"{seg.Text}\"");
        }
        Console.WriteLine();

        // Region-based extraction with partial word inclusion
        // When includePartialWords is true, words that start just outside the region
        // but extend into it (based on estimated bounding box) are included.
        Console.WriteLine("  Partial word inclusion demo:");
        var narrowRegion = new PdfRegion(50, 400, 200, 100);

        string strictText = reader.ExtractTextFromRegion(0, narrowRegion, includePartialWords: false);
        string partialText = reader.ExtractTextFromRegion(0, narrowRegion, includePartialWords: true);

        var strictSegments = reader.ExtractTextSegmentsFromRegion(0, narrowRegion, includePartialWords: false);
        var partialSegments = reader.ExtractTextSegmentsFromRegion(0, narrowRegion, includePartialWords: true);

        Console.WriteLine($"    Strict mode (start position only):  {strictSegments.Count} segments");
        Console.WriteLine($"    Partial mode (bounding box overlap): {partialSegments.Count} segments");
        if (partialSegments.Count > strictSegments.Count)
        {
            Console.WriteLine($"    → Partial mode found {partialSegments.Count - strictSegments.Count} additional segment(s) at region boundaries");
        }

        Console.WriteLine("  Done.");
    }
}
