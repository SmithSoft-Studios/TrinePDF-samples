// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
// Quickstart for the TrinePDF package: a PDF with text, a table and an image, then the text read back.
using TrinePDF.Core;
using TrinePDF.Reader;
using TrinePDF.Tables;

using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
doc.Title = "TrinePDF Quickstart";
doc.AddPage();

// Text
doc.SetFont("Helvetica", FontStyle.Bold, 16);
doc.Cell(0, 10, "Hello from TrinePDF!", newLine: true);

// A table
var table = new TableBuilder()
    .SetColumns(new TableColumn(60, ColumnType.Absolute), new TableColumn(30, ColumnType.Absolute))
    .AddHeaderRow().AddCell("Fruit").AddCell("Qty")
    .AddRow().AddCell("Apples").AddCell("3")
    .AddRow().AddCell("Pears").AddCell("5")
    .Build();
doc.SetFont("Helvetica", FontStyle.None, 11);
new TableLayoutEngine().Render(doc, table, doc.GetX(), doc.GetY(), 90);

// An image (a 2x2 pixel PNG; use doc.Image("photo.jpg", x, y, w, h) for a file)
byte[] png = Convert.FromBase64String(
    "iVBORw0KGgoAAAANSUhEUgAAAAIAAAACCAIAAAD91JpzAAAAEUlEQVR4nGP4zwAEIOI/kAAAG/ID/VxhF44AAAAASUVORK5CYII=");
doc.Image(png, ImageFormat.PNG, doc.GetX(), doc.GetY() + 5, 20, 20);

byte[] pdf = doc.ToByteArray();
File.WriteAllBytes("quickstart.pdf", pdf);

// Read the text back
var reader = PdfReader.Open(pdf);
string text = reader.ExtractText(0);
Console.WriteLine(text);

string[] expected = ["Hello from TrinePDF!", "Fruit", "Qty", "Apples", "3", "Pears", "5"];
string[] missing = expected.Where(e => !text.Contains(e, StringComparison.Ordinal)).ToArray();
if (missing.Length > 0)
{
    Console.Error.WriteLine($"FAIL: extracted text is missing: {string.Join(", ", missing)}");
    return 1;
}

// Without a license key the page also carries the evaluation stamp image, so look for the 2x2 image itself.
var images = reader.GetPageImages(0);
if (images.Count(i => i.Width == 2 && i.Height == 2) != 1)
{
    Console.Error.WriteLine($"FAIL: expected one 2x2 image on page 1, found {images.Count} image(s)");
    return 1;
}

Console.WriteLine("OK: Quickstart.Core");
return 0;
