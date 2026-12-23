// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates HTML form to AcroForm conversion with style preservation.
/// Shows how inline CSS styles on HTML form elements map to PDF field styling.
/// </summary>
public static class HtmlFormConversionExample
{
    public static void Run()
    {
        Console.WriteLine("=== HTML Form to AcroForm Conversion ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "HTML Form Conversion Example", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 6, "This form was generated from HTML with preserveStyles=true.", newLine: true);
        doc.Ln(5);

        // ── HTML form with inline styles ─────────────────────────────────
        const string html = """
            <form action="https://example.com/register">
                <input type="text" name="fullName" value="Jane Doe"
                       style="background-color: #f0f8ff; border: 2px solid #4a90d9; font-size: 12px; color: #333;" />

                <input type="email" name="email"
                       style="background-color: #fff; border: 1px solid #ccc; font-size: 11px;" />

                <input type="password" name="password"
                       style="background-color: #fafafa; border: 1px solid #999;" />

                <input type="text" name="phone" readonly
                       style="background-color: #eee; color: #666;" />

                <select name="department" style="font-size: 11px; background-color: #f5f5f5;">
                    <option>Engineering</option>
                    <option>Marketing</option>
                    <option>Sales</option>
                    <option>Support</option>
                </select>

                <select name="skills" multiple style="background-color: #f0fff0;">
                    <option>C#</option>
                    <option>JavaScript</option>
                    <option>Python</option>
                    <option>SQL</option>
                </select>

                <textarea name="bio" style="background-color: #fffff0; border: 1px dashed #999; font-size: 10px;">
                    Tell us about yourself...
                </textarea>

                <input type="checkbox" name="newsletter" />

                <input type="file" name="resume" />

                <input type="submit" value="Register" style="background-color: #28a745; color: #fff; font-size: 12px;" />
                <input type="reset" value="Clear" style="background-color: #dc3545; color: #fff;" />
            </form>
            """;

        doc.AddHtmlForm(html, 15, doc.GetY(), 170, preserveStyles: true);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "html_form_conversion.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
        Console.WriteLine("  HTML form elements converted to AcroForm fields with CSS styles preserved.");
    }
}
