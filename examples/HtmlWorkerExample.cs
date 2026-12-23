// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates the lightweight HTML Worker for inline HTML rendering.
/// </summary>
public static class HtmlWorkerExample
{
    public static void Run()
    {
        Console.WriteLine("=== HTML Worker Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "HTML Worker Example", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);

        // ── Basic HTML ─────────────────────────────────────────────────
        doc.WriteHtml("<p>This is a <b>bold</b> and <i>italic</i> paragraph rendered from HTML.</p>");

        doc.WriteHtml("<p style='color: #0066cc;'>This text is rendered in blue using inline CSS.</p>");

        // ── HTML list ──────────────────────────────────────────────────
        doc.WriteHtml(@"
<h3>Features:</h3>
<ul>
    <li>Bold, italic, and underline support</li>
    <li>Inline CSS color parsing</li>
    <li>Table rendering</li>
    <li>Paragraph and heading tags</li>
</ul>
");

        // ── HTML table ─────────────────────────────────────────────────
        doc.WriteHtml(@"
<table border='1'>
    <tr><th>Name</th><th>Score</th><th>Grade</th></tr>
    <tr><td>Alice</td><td>95</td><td>A</td></tr>
    <tr><td>Bob</td><td>87</td><td>B+</td></tr>
    <tr><td>Carol</td><td>92</td><td>A-</td></tr>
</table>
", 150);

        doc.Ln(10);

        // ── HTML Form to AcroForm ──────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "HTML Form Conversion:", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);

        doc.AddHtmlForm(@"
<form>
    <input type='text' name='fullName' value='Jane Doe' />
    <select name='department'>
        <option>Engineering</option>
        <option>Marketing</option>
        <option>Sales</option>
    </select>
</form>
", doc.GetX(), doc.GetY(), 120);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "html_worker.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Generated {doc.Pages.Count} page(s)");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
