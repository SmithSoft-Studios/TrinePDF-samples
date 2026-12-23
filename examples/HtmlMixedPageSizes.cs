// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Html;

namespace TrinePDF.Examples;

/// <summary>
/// Converts one HTML document whose pages change size and orientation through CSS: an A4 portrait summary, an A4
/// landscape table and an A3 landscape schedule, chosen with named pages. Every page gets a footer with its page
/// number, placed for its own size, and the sign-off field is fillable. Requires the TrinePDF.Html package.
/// </summary>
public static class HtmlMixedPageSizes
{
    /// <summary>The document: A4 portrait by default, with named pages for the wide parts.</summary>
    public const string Html = """
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="UTF-8">
          <style>
            @page { size: A4 portrait; margin: 20mm 15mm }
            @page wide { size: A4 landscape; margin: 15mm }
            @page sheet { size: A3 landscape; margin: 15mm }
            .wide { page: wide }
            .sheet { page: sheet }
            body { font-family: Arial, sans-serif; color: #222; margin: 0 }
            h1 { color: #185744; margin-top: 0 }
            table { border-collapse: collapse; width: 100% }
            th, td { border: 1px solid #99a; padding: 4px 6px; font-size: 12px; text-align: left }
            th { background: #e6efe9 }
            input { font: 14px Arial, sans-serif; width: 260px; border: 1px solid #889; padding: 3px }
          </style>
        </head>
        <body>
          <section>
            <h1>Quarterly report</h1>
            <p>This page is A4 portrait, from the document's default <code>@page</code> rule. The next part uses the
               named page <code>wide</code> (A4 landscape) and the last the named page <code>sheet</code> (A3
               landscape). Chromium starts a new page whenever the named page changes.</p>
          </section>
          <section class="wide">
            <h1>Sales by region (A4 landscape)</h1>
            <table>
              <tr><th>Region</th><th>January</th><th>February</th><th>March</th><th>April</th><th>May</th><th>June</th></tr>
              <tr><td>North</td><td>120</td><td>131</td><td>140</td><td>152</td><td>149</td><td>160</td></tr>
              <tr><td>South</td><td>98</td><td>102</td><td>110</td><td>115</td><td>121</td><td>119</td></tr>
              <tr><td>East</td><td>143</td><td>150</td><td>148</td><td>161</td><td>170</td><td>176</td></tr>
              <tr><td>West</td><td>87</td><td>90</td><td>95</td><td>99</td><td>104</td><td>110</td></tr>
            </table>
          </section>
          <section class="sheet">
            <h1>Production schedule (A3 landscape)</h1>
            <table>
              <tr><th>Line</th><th>Week 1</th><th>Week 2</th><th>Week 3</th><th>Week 4</th><th>Week 5</th>
                  <th>Week 6</th><th>Week 7</th><th>Week 8</th><th>Week 9</th><th>Week 10</th></tr>
              <tr><td>Line A</td><td>Setup</td><td>Run</td><td>Run</td><td>Run</td><td>Service</td><td>Run</td>
                  <td>Run</td><td>Run</td><td>Run</td><td>Audit</td></tr>
              <tr><td>Line B</td><td>Run</td><td>Run</td><td>Service</td><td>Run</td><td>Run</td><td>Run</td>
                  <td>Setup</td><td>Run</td><td>Run</td><td>Run</td></tr>
            </table>
            <p><label for="approved">Approved by </label><input id="approved" name="approved" type="text"></p>
          </section>
        </body>
        </html>
        """;

    /// <summary>Runs the example and writes html_mixed_page_sizes.pdf, or <paramref name="outputPath"/>.</summary>
    public static async Task RunAsync(string? outputPath = null)
    {
        Console.WriteLine("=== HTML to PDF: page sizes from CSS ===");
        outputPath ??= Path.Combine(AppContext.BaseDirectory, "html_mixed_page_sizes.pdf");

        await using var converter = new HtmlToPdfConverter();
        await converter.ConvertToFileAsync(Html, outputPath, new HtmlPdfOptions
        {
            Title = "Quarterly report",
            // Each page's size and orientation come from its @page rule; pages without one would use PageSize and
            // Orientation. The @page margins apply instead of MarginTop and the others.
            PageSizeSource = HtmlPageSizeSource.Css,
            Forms = new HtmlFormOptions(),
            PageFurniture = new HtmlPageFurniture
            {
                Layout = HtmlFurnitureLayout.Overlay,
                FooterHeight = 12,
                Rules =
                [
                    new(HtmlPageSelection.All, Footer: HtmlFurnitureContent.Replace(
                        "<div style='text-align:center;font-size:9px'>Page <span class='pageNumber'></span> of "
                        + "<span class='totalPages'></span></div>")),
                ],
            },
        });

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
