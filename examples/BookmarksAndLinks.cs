// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates bookmarks and link annotations.
/// Creates 3 pages with top-level and child bookmarks, an external URL link,
/// and an internal link to page 3.
/// </summary>
public static class BookmarksAndLinks
{
    public static void Run()
    {
        Console.WriteLine("=== Bookmarks and Links ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);

        // ── Page 1: Introduction ─────────────────────────────────────────
        doc.AddPage();
        doc.Bookmark("Chapter 1: Introduction", 0);

        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Chapter 1: Introduction", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetTextColor(0, 0, 0);
        doc.MultiCell(0, 6,
            "This is the introduction page. It demonstrates top-level bookmarks " +
            "that appear in the PDF outline panel. Use the bookmark panel in your " +
            "PDF viewer to navigate between chapters.");
        doc.Ln(5);

        // Child bookmark within page 1
        doc.Bookmark("1.1 Overview", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "1.1 Overview", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "This subsection is bookmarked at level 1, appearing as a child " +
            "under Chapter 1 in the outline tree.");
        doc.Ln(3);

        doc.Bookmark("1.2 External Link", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "1.2 External Link", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Cell(0, 6, "Click the link below to visit the TrinePDF repository:", newLine: true);
        doc.Ln(2);

        // External URL link annotation: clickable area at current position
        double linkX = doc.GetX();
        double linkY = doc.GetY();
        doc.SetTextColor(0, 0, 255);
        doc.Cell(0, 7, "https://github.com/SmithSoft-Studios/TrinePDF", newLine: true);
        doc.Link(linkX, linkY, 170, 7, "https://github.com/SmithSoft-Studios/TrinePDF");

        // ── Page 2: Details ──────────────────────────────────────────────
        doc.AddPage();
        doc.Bookmark("Chapter 2: Details", 0);

        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Chapter 2: Details", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetTextColor(0, 0, 0);
        doc.MultiCell(0, 6,
            "This is the second chapter. It provides more detail about the PDF " +
            "document structure. Bookmarks help readers navigate long documents.");
        doc.Ln(5);

        // Child bookmarks on page 2
        doc.Bookmark("2.1 Subsection A", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "2.1 Subsection A", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Cell(0, 6, "Content of subsection A.", newLine: true);
        doc.Ln(3);

        doc.Bookmark("2.2 Subsection B", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "2.2 Subsection B", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.Cell(0, 6, "Content of subsection B.", newLine: true);
        doc.Ln(5);

        // Internal link to page 3 (0-based: page index 2)
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetTextColor(0, 0, 200);
        double ilX = doc.GetX();
        double ilY = doc.GetY();
        doc.Cell(0, 7, "Click here to jump to Chapter 3 (Page 3) >>", newLine: true);
        doc.InternalLink(ilX, ilY, 170, 7, 2);

        // ── Page 3: Conclusion ───────────────────────────────────────────
        doc.AddPage();
        doc.Bookmark("Chapter 3: Conclusion", 0);

        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Chapter 3: Conclusion", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetTextColor(0, 0, 0);
        doc.MultiCell(0, 6,
            "This is the final chapter. You may have arrived here by clicking " +
            "the internal link on page 2. Bookmarks and links make PDFs " +
            "interactive and easy to navigate.");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "bookmarks_and_links.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
