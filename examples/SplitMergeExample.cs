// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Merge;
using TrinePDF.Reader;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates splitting a PDF by page range and merging multiple PDFs.
/// </summary>
public static class SplitMergeExample
{
    public static void Run()
    {
        Console.WriteLine("=== Split and Merge Example ===");

        // Create a 4-page PDF to work with
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        for (int i = 1; i <= 4; i++)
        {
            doc.AddPage();
            doc.SetFont("Helvetica", FontStyle.Bold, 24);
            doc.Cell(0, 20, $"Page {i}", newLine: true, align: TextAlign.Center);
        }
        byte[] originalPdf = doc.ToByteArray();
        Console.WriteLine($"  Created 4-page PDF: {originalPdf.Length} bytes");

        // ── Split ──────────────────────────────────────────────────────
        var reader = PdfReader.Open(originalPdf);
        byte[] firstHalf = PdfSplitter.Split(reader, 0, 1);
        byte[] secondHalf = PdfSplitter.Split(reader, 2, 3);
        Console.WriteLine($"  Split: first half = {PdfReader.Open(firstHalf).PageCount} pages, " +
            $"second half = {PdfReader.Open(secondHalf).PageCount} pages");

        // ── Merge ──────────────────────────────────────────────────────
        var merger = new PdfMerger();
        merger.AddDocument(firstHalf);
        merger.AddDocument(secondHalf);

        using var mergedStream = new MemoryStream();
        merger.Save(mergedStream);
        byte[] mergedPdf = mergedStream.ToArray();

        var mergedReader = PdfReader.Open(mergedPdf);
        Console.WriteLine($"  Merged result: {mergedReader.PageCount} pages, {mergedPdf.Length} bytes");
        Console.WriteLine("  Done.");
    }
}
