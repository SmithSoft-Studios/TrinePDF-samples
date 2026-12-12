// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Html;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates HTML-to-PDF conversion using HtmlToPdfConverter.
/// Requires the TrinePDF.Html package (PuppeteerSharp / headless Chromium).
/// Note: The first run will download the Chromium browser automatically.
/// </summary>
public static class HtmlToPdf
{
    /// <summary>
    /// Runs the HTML-to-PDF conversion example.
    /// This method is async because HtmlToPdfConverter uses PuppeteerSharp under the hood.
    /// </summary>
    public static async Task RunAsync()
    {
        Console.WriteLine("=== HTML to PDF ===");

        // Define the HTML content to convert
        string htmlContent = """
            <!DOCTYPE html>
            <html lang="en">
            <head>
                <meta charset="UTF-8">
                <style>
                    body {
                        font-family: Arial, sans-serif;
                        margin: 20mm;
                        color: #333;
                    }
                    h1 {
                        color: #003366;
                        border-bottom: 2px solid #003366;
                        padding-bottom: 8px;
                    }
                    h2 {
                        color: #006644;
                        margin-top: 20px;
                    }
                    p {
                        line-height: 1.6;
                    }
                    .highlight {
                        background-color: #FFFFCC;
                        padding: 10px;
                        border-left: 4px solid #FFAA00;
                        margin: 15px 0;
                    }
                    table {
                        border-collapse: collapse;
                        width: 100%;
                        margin-top: 15px;
                    }
                    th, td {
                        border: 1px solid #CCC;
                        padding: 8px 12px;
                        text-align: left;
                    }
                    th {
                        background-color: #003366;
                        color: white;
                    }
                    tr:nth-child(even) {
                        background-color: #F5F5F5;
                    }
                </style>
            </head>
            <body>
                <h1>HTML to PDF Conversion</h1>
                <p>
                    This PDF was generated from HTML using <strong>TrinePDF.Html</strong>,
                    which leverages PuppeteerSharp to render HTML via headless Chromium.
                </p>

                <div class="highlight">
                    <strong>Tip:</strong> You can use full CSS styling, tables, images, and
                    modern HTML features since the rendering engine is Chromium.
                </div>

                <h2>Sample Data Table</h2>
                <table>
                    <thead>
                        <tr>
                            <th>Feature</th>
                            <th>Status</th>
                            <th>Notes</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>Text Rendering</td>
                            <td>Supported</td>
                            <td>Full font support via Chromium</td>
                        </tr>
                        <tr>
                            <td>CSS Styling</td>
                            <td>Supported</td>
                            <td>Flexbox, Grid, etc.</td>
                        </tr>
                        <tr>
                            <td>Images</td>
                            <td>Supported</td>
                            <td>Base64 or URL references</td>
                        </tr>
                        <tr>
                            <td>JavaScript</td>
                            <td>Supported</td>
                            <td>Executes before PDF capture</td>
                        </tr>
                    </tbody>
                </table>
            </body>
            </html>
            """;

        var outputPath = Path.Combine(AppContext.BaseDirectory, "html_to_pdf.pdf");

        // Use HtmlToPdfConverter to render the HTML and save to file
        await using var converter = new HtmlToPdfConverter();
        await converter.ConvertToFileAsync(htmlContent, outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
