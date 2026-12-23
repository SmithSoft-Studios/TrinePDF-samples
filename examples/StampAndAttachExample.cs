// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates stamp annotations and file attachments.
/// </summary>
public static class StampAndAttachExample
{
    public static void Run()
    {
        Console.WriteLine("=== Stamp Annotations & File Attachments Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "Stamp Annotations & Attachments", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.Cell(0, 8, "This document contains stamp annotations:", newLine: true);
        doc.Ln(5);

        // Add stamp annotations
        doc.AddStampAnnotation(StampType.Draft, 20, doc.GetY(), 60, 20);
        doc.AddStampAnnotation(StampType.Confidential, 90, doc.GetY(), 60, 20);
        doc.SetY(doc.GetY() + 30);

        doc.AddStampAnnotation(StampType.Approved, 20, doc.GetY(), 60, 20);
        doc.AddStampAnnotation(StampType.ForComment, 90, doc.GetY(), 60, 20);
        doc.SetY(doc.GetY() + 30);

        // Attach a file
        doc.Cell(0, 8, "A CSV file is embedded as an attachment.", newLine: true);
        var csvData = System.Text.Encoding.UTF8.GetBytes("Name,Age,City\nAlice,30,New York\nBob,25,London\n");
        doc.AttachFile("data.csv", csvData, "text/csv");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "stamp_and_attach.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Generated {doc.Pages.Count} page(s) with stamps and attachment");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
