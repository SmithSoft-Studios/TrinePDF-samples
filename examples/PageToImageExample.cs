// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Reader;

namespace TrinePDF.Examples;

/// <summary>
/// Draws a page of a PDF as a picture: a PNG for a preview or thumbnail, and a JPEG at print resolution.
/// </summary>
public static class PageToImageExample
{
    public static void Run()
    {
        Console.WriteLine("=== Page to Image ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 24);
        doc.Cell(0, 14, "Page to image", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.Cell(0, 8, "This page is drawn as a PNG and as a JPEG.", newLine: true);
        doc.SetFillColor(0, 102, 204);
        doc.Rect(15, 50, 60, 30, DrawStyle.Fill);

        var reader = PdfReader.Open(doc.ToByteArray());

        byte[] png = reader.RenderPage(0);                                        // 150 dpi PNG
        byte[] jpeg = reader.RenderPage(0, dpi: 300, format: ImageFormat.JPEG);   // 300 dpi JPEG

        var pngPath = Path.Combine(AppContext.BaseDirectory, "page_to_image.png");
        var jpegPath = Path.Combine(AppContext.BaseDirectory, "page_to_image.jpg");
        File.WriteAllBytes(pngPath, png);
        File.WriteAllBytes(jpegPath, jpeg);

        Console.WriteLine($"  PNG  {png.Length:N0} bytes: {pngPath}");
        Console.WriteLine($"  JPEG {jpeg.Length:N0} bytes: {jpegPath}");
    }
}
