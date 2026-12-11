// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
// Quickstart for the TrinePDF.Html.Inline package: render a short HTML snippet into a PDF page (no browser).
using TrinePDF.Core;
using TrinePDF.Html.Inline;
using TrinePDF.Reader;

using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
doc.SetInlineHtmlRenderer(new InlineHtmlRenderer());
doc.AddPage();

doc.WriteHTML("""
    <h1>Inline HTML</h1>
    <p>This paragraph was rendered without a browser.</p>
    <ul><li><b>Bold item</b></li><li><i>Italic item</i></li></ul>
    """);

byte[] pdf = doc.ToByteArray();
File.WriteAllBytes("quickstart-html-inline.pdf", pdf);

string text = PdfReader.Open(pdf).ExtractText(0);
Console.WriteLine(text);

string[] expected = ["Inline HTML", "This paragraph was rendered without a browser.", "Bold item", "Italic item"];
string[] missing = expected.Where(e => !text.Contains(e, StringComparison.Ordinal)).ToArray();
if (missing.Length > 0)
{
    Console.Error.WriteLine($"FAIL: extracted text is missing: {string.Join(", ", missing)}");
    return 1;
}

Console.WriteLine("OK: Quickstart.HtmlInline");
return 0;
