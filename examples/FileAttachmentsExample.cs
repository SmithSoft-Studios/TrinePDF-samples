// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Text;
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates embedding file attachments in a PDF document.
/// Attaches multiple file types (CSV, JSON, plain text) using doc.AttachFile()
/// and explains how PDF viewers surface them in an attachments panel.
/// </summary>
public static class FileAttachmentsExample
{
    public static void Run()
    {
        Console.WriteLine("=== File Attachments Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "File Attachments Demo";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // Title
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "PDF File Attachments", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetTextColor(30, 30, 30);
        doc.MultiCell(0, 6,
            "This PDF document has embedded file attachments. In most PDF viewers, " +
            "attachments appear in a side panel or under the attachments menu. " +
            "The files can be saved from the viewer to the local file system.");
        doc.Ln(8);

        // Attachment 1: CSV data
        string csvContent = "Name,Email,Department\n"
            + "Alice Smith,alice@example.com,Engineering\n"
            + "Bob Jones,bob@example.com,Marketing\n"
            + "Carol White,carol@example.com,Finance\n"
            + "David Brown,david@example.com,Engineering\n";
        byte[] csvData = Encoding.UTF8.GetBytes(csvContent);
        doc.AttachFile("employees.csv", csvData, "text/csv");

        // Attachment 2: JSON configuration
        string jsonContent = """
            {
              "application": "TrinePDF",
              "version": "1.0.0",
              "settings": {
                "defaultPageSize": "A4",
                "defaultOrientation": "Portrait",
                "fontSubsetting": true,
                "compression": "Balanced"
              }
            }
            """;
        byte[] jsonData = Encoding.UTF8.GetBytes(jsonContent);
        doc.AttachFile("config.json", jsonData, "application/json");

        // Attachment 3: Plain text notes
        string notesContent = "TrinePDF File Attachments Example\n"
            + "==================================\n\n"
            + "This text file was embedded as an attachment in a PDF document.\n"
            + "File attachments are useful for distributing supplementary data\n"
            + "alongside the main PDF content.\n\n"
            + "Common use cases:\n"
            + "  - Source data for charts and tables\n"
            + "  - Configuration files\n"
            + "  - Legal documents and contracts\n"
            + "  - XML or JSON data exports\n";
        byte[] notesData = Encoding.UTF8.GetBytes(notesContent);
        doc.AttachFile("notes.txt", notesData, "text/plain");

        // Attachment 4: Binary data (simulated small image placeholder)
        byte[] binaryData = new byte[256];
        for (int i = 0; i < binaryData.Length; i++)
            binaryData[i] = (byte)(i % 256);
        doc.AttachFile("sample_data.bin", binaryData, "application/octet-stream");

        // Document the attachments on the page
        doc.SetFont("Helvetica", FontStyle.Bold, 14);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 8, "Embedded Attachments:", newLine: true);
        doc.Ln(4);

        doc.SetFont("Courier", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);
        doc.Cell(0, 6, $"  1. employees.csv   ({csvData.Length:N0} bytes)  text/csv", newLine: true);
        doc.Cell(0, 6, $"  2. config.json     ({jsonData.Length:N0} bytes)  application/json", newLine: true);
        doc.Cell(0, 6, $"  3. notes.txt       ({notesData.Length:N0} bytes)  text/plain", newLine: true);
        doc.Cell(0, 6, $"  4. sample_data.bin ({binaryData.Length:N0} bytes)  application/octet-stream", newLine: true);
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.SetTextColor(120, 120, 120);
        doc.MultiCell(0, 5,
            "Note: Open this PDF in a viewer that supports attachments (e.g., Adobe Acrobat, " +
            "Foxit Reader, or Evince) and look for the paperclip icon or attachments panel " +
            "to access the embedded files.");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "file_attachments_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Attached 4 files to document:");
        Console.WriteLine($"    employees.csv   ({csvData.Length:N0} bytes)");
        Console.WriteLine($"    config.json     ({jsonData.Length:N0} bytes)");
        Console.WriteLine($"    notes.txt       ({notesData.Length:N0} bytes)");
        Console.WriteLine($"    sample_data.bin ({binaryData.Length:N0} bytes)");
        Console.WriteLine($"  Saved to: {outputPath}");
        Console.WriteLine("  Done.");
    }
}
