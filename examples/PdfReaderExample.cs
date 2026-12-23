// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Reader;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates opening existing PDFs, inspecting properties, and extracting text.
/// </summary>
public static class PdfReaderExample
{
    public static void Run()
    {
        Console.WriteLine("=== PDF Reader Example ===");

        // First, create a simple PDF to read back
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Sample Document";
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.None, 14);
        doc.Cell(0, 10, "Hello from TrinePDF!", newLine: true);
        doc.Cell(0, 8, "This text will be extracted.");

        byte[] pdfBytes = doc.ToByteArray();
        Console.WriteLine($"  Created test PDF: {pdfBytes.Length} bytes");

        // Open and inspect the PDF
        var reader = PdfReader.Open(pdfBytes);
        Console.WriteLine($"  PDF Version: {reader.Version}");
        Console.WriteLine($"  Page Count: {reader.PageCount}");
        Console.WriteLine($"  Is Encrypted: {reader.IsEncrypted}");

        // Extract text
        string text = reader.ExtractAllText();
        Console.WriteLine($"  Extracted text: \"{text.Trim()}\"");

        // Extract positioned segments
        var segments = reader.ExtractTextSegments(0);
        Console.WriteLine($"  Text segments on page 1: {segments.Count}");
        foreach (var seg in segments)
        {
            Console.WriteLine($"    [{seg.X:F0},{seg.Y:F0}] \"{seg.Text}\" (font={seg.FontName}, size={seg.FontSize:F0}pt)");
        }

        Console.WriteLine("  Done.");
    }
}
