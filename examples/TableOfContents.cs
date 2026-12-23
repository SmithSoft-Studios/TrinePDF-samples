// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates Table of Contents generation.
/// Creates a document with chapters and sections using Bookmark(), then generates
/// a TOC with AddTOC() that includes dot leaders, indentation, and internal links.
/// </summary>
public static class TableOfContents
{
    public static void Run()
    {
        Console.WriteLine("=== Table of Contents Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);

        // ── Chapter 1 ───────────────────────────────────────────────────────
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.Bookmark("Chapter 1: Introduction", 0);
        doc.Cell(0, 12, "Chapter 1: Introduction", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "This document demonstrates the Table of Contents generation feature " +
            "of TrinePDF. Each chapter and section is bookmarked, and a TOC is " +
            "automatically generated with page references and clickable links.");
        doc.Ln(5);

        doc.Bookmark("1.1 Purpose", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "1.1 Purpose", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "The purpose of this example is to show how bookmarks are collected " +
            "and rendered into a formatted table of contents.");
        doc.Ln(3);

        doc.Bookmark("1.2 Scope", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "1.2 Scope", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "This covers basic TOC generation including nested levels, dot leaders, " +
            "and right-aligned page numbers.");

        // ── Chapter 2 ───────────────────────────────────────────────────────
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.Bookmark("Chapter 2: Implementation", 0);
        doc.Cell(0, 12, "Chapter 2: Implementation", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "The implementation uses the TocGenerator class to extract bookmark " +
            "entries and render them as formatted TOC pages.");
        doc.Ln(5);

        doc.Bookmark("2.1 Architecture", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "2.1 Architecture", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "The TocGenerator extracts entries from PdfDocument.Outlines and renders " +
            "each entry with appropriate indentation and formatting.");
        doc.Ln(3);

        doc.Bookmark("2.2 Rendering", 1);
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.Cell(0, 8, "2.2 Rendering", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "Each TOC entry is rendered with the title on the left, dot leaders " +
            "filling the space, and the page number right-aligned.");

        // ── Chapter 3 ───────────────────────────────────────────────────────
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.Bookmark("Chapter 3: Conclusion", 0);
        doc.Cell(0, 12, "Chapter 3: Conclusion", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "The Table of Contents feature provides readers with an overview of " +
            "the document structure and quick navigation via internal links.");

        // ── Generate TOC (appended as final pages) ──────────────────────────
        doc.AddTOC();

        var outputPath = Path.Combine(AppContext.BaseDirectory, "table_of_contents.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
        Console.WriteLine($"  Total pages: {doc.Pages.Count} (3 content + TOC pages)");
    }
}
