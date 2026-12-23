// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
// Quickstart for the TrinePDF.Html package: full HTML and CSS to PDF through headless Chromium (PuppeteerSharp).
// The first run downloads Chromium, so it needs network access.
using TrinePDF.Html;
using TrinePDF.Reader;

const string html = """
    <html>
      <body style="font-family: sans-serif">
        <h1 style="color: #003366">Hello from Chromium</h1>
        <p>Full CSS layout, rendered by <strong>TrinePDF.Html</strong>.</p>
      </body>
    </html>
    """;

await using var converter = new HtmlToPdfConverter();
byte[] pdf = await converter.ConvertAsync(html, new HtmlPdfOptions { Title = "TrinePDF Quickstart" });
File.WriteAllBytes("quickstart-html.pdf", pdf);

string text = PdfReader.Open(pdf).ExtractText(0);
Console.WriteLine(text);

string[] expected = ["Hello from Chromium", "TrinePDF.Html"];
string[] missing = expected.Where(e => !text.Contains(e, StringComparison.Ordinal)).ToArray();
if (missing.Length > 0)
{
    Console.Error.WriteLine($"FAIL: extracted text is missing: {string.Join(", ", missing)}");
    return 1;
}

Console.WriteLine("OK: Quickstart.Html");
return 0;
