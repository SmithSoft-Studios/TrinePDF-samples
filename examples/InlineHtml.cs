// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Html.Inline;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates inline HTML rendering to PDF.
/// </summary>
public static class InlineHtml
{
    public static void Run()
    {
        Console.WriteLine("=== Inline HTML Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetInlineHtmlRenderer(new InlineHtmlRenderer());
        doc.AddPage();

        var html = """
            <h1>Inline HTML Rendering</h1>
            <p>This PDF was generated from <b>HTML markup</b> using the <i>TrinePDF</i> inline renderer.</p>
            <h2>Features</h2>
            <ul>
                <li>Bold, <b>italic</b>, and <u>underline</u> text</li>
                <li>Headings (h1-h6)</li>
                <li>Ordered and unordered lists</li>
                <li>Tables with headers</li>
                <li>Links and color support</li>
            </ul>
            <h2>Sample Table</h2>
            <table border="1">
                <tr><th>Feature</th><th>Status</th></tr>
                <tr><td>Text formatting</td><td>Complete</td></tr>
                <tr><td>Lists</td><td>Complete</td></tr>
                <tr><td>Tables</td><td>Complete</td></tr>
            </table>
            <p style="color: #0066CC;">This text is styled with inline CSS.</p>
            <p>Visit <a href="https://trinepdf.smithsoft.co.za/">the TrinePDF website</a></p>
            """;

        doc.WriteHTML(html);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "inline_html.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
