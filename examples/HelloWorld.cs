// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Minimal "Hello, World!" PDF example.
/// Creates a single-page A4 document with one line of text.
/// </summary>
public static class HelloWorld
{
    public static void Run()
    {
        Console.WriteLine("=== Hello World ===");

        // Create a new PDF document: portrait orientation, millimeters, A4 page size
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);

        // Add the first (and only) page
        doc.AddPage();

        // Set the font to Helvetica, 16 point
        doc.SetFont("Helvetica", FontStyle.None, 16);

        // Output a single cell spanning the full page width with centered text
        // width=0 means "fill to right margin"
        doc.Cell(0, 10, "Hello, World!", newLine: true, align: TextAlign.Center);

        // Save the PDF to the application's output directory
        var outputPath = Path.Combine(AppContext.BaseDirectory, "hello_world.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
