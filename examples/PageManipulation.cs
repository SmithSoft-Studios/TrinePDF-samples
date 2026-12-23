// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Page Manipulation example.
/// Demonstrates MovePage, DeletePage, and CopyPage operations.
/// </summary>
public static class PageManipulation
{
    public static void Run()
    {
        Console.WriteLine("=== Page Manipulation ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetFont("Helvetica", FontStyle.None, 14);

        // Create 5 pages with labeled content
        for (var i = 1; i <= 5; i++)
        {
            doc.AddPage();
            doc.Cell(0, 10, $"This is Page {i}", newLine: true, align: TextAlign.Center);
        }

        Console.WriteLine($"  Initial page count: {doc.Pages.Count}");

        // Move page 3 (index 2) to position 0
        doc.MovePage(2, 0);
        Console.WriteLine("  Moved page 3 to position 0");

        // Delete page at index 4 (the last page)
        doc.DeletePage(4);
        Console.WriteLine("  Deleted page at index 4");

        Console.WriteLine($"  Final page count: {doc.Pages.Count}");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "page_manipulation.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
