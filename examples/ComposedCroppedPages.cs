// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using TrinePDF.Core;
using TrinePDF.Html;
using TrinePDF.Html.Composition;

namespace TrinePDF.Examples;

/// <summary>
/// Composes an HTML cover with an existing PDF whose page is cropped: its <c>/CropBox</c> hides a wide scanner
/// margin. The header, the footer with document page numbers and the visible signature are placed on the area a
/// viewer displays, so they sit where they would on an uncropped page of that size. Requires the TrinePDF.Html
/// package.
/// </summary>
public static class ComposedCroppedPages
{
    /// <summary>Runs the example and writes composed_cropped_pages.pdf, or <paramref name="outputPath"/>.</summary>
    public static async Task RunAsync(string? outputPath = null)
    {
        Console.WriteLine("=== Composing documents: cropped PDF pages ===");
        outputPath ??= Path.Combine(AppContext.BaseDirectory, "composed_cropped_pages.pdf");

        using var certificate = CreateDemoCertificate();
        var composition = new PdfComposition
        {
            Sections =
            [
                HtmlSection.FromHtml("<!doctype html><html><body style='font-family:Arial,sans-serif'>"
                        + "<h1>Signed delivery note</h1><p>The next page is a scanned PDF whose crop box hides "
                        + "the scanner margin. Its header, footer and signature sit on the displayed area.</p>"
                        + "</body></html>")
                    with { Name = "cover", Bookmark = "Cover" },
                PdfSection.FromBytes(CroppedScan()) with { Name = "scan", Bookmark = "Delivery note" },
            ],
            Output = new CompositionOutput
            {
                Title = "Signed delivery note",
                DocumentFurniture = new HtmlPageFurniture
                {
                    HeaderHeight = 12, FooterHeight = 12,
                    Rules =
                    [
                        new(HtmlPageSelection.All,
                            Header: HtmlFurnitureContent.Replace(
                                "<div style='text-align:right'><span class='sectionTitle'></span></div>"),
                            Footer: HtmlFurnitureContent.Replace(
                                "<div style='text-align:center'>Page <span class='documentPageNumber'></span> of "
                                + "<span class='documentTotalPages'></span></div>")),
                    ],
                },
                Signing = new CompositionSigning
                {
                    Certificate = certificate,
                    Reason = "Delivery accepted",
                    Appearance = new CompositionSignatureAppearance
                    {
                        // X and Y are measured from the top-left corner of the displayed (cropped) area.
                        Page = SignaturePage.Last,
                        X = 250, Y = 560, Width = 200, Height = 60,
                        DrawOnPage = true,
                    },
                },
            },
        };

        await using var composer = new PdfComposer();
        var report = await composer.ComposeToFileAsync(composition, outputPath);
        foreach (var section in report.Sections)
            Console.WriteLine($"  {section.Name}: first page {section.FirstPage}, {section.PageCount} page(s)");
        Console.WriteLine($"  Signed: {report.Signed}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    /// <summary>An A4 page with a grey scanner margin, cropped to the 60-point-inset area inside it.</summary>
    private static byte[] CroppedScan()
    {
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        var page = doc.AddPage();
        doc.SetFillColor(190, 190, 190);
        doc.Rect(0, 0, 210, 297, DrawStyle.Fill);
        doc.SetFillColor(255, 255, 255);
        doc.Rect(21.2, 21.2, 167.6, 254.6, DrawStyle.Fill);
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetXY(30, 40);
        doc.Cell(0, 10, "Delivery note 0042");
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetXY(30, 55);
        doc.MultiCell(150, 6, "Twelve cartons received in good order. This page is cropped: a viewer shows only "
            + "the white area, and the composer places the furniture and the signature on it.");
        // Points, bottom-left origin: hide 60 points of grey margin on every side.
        page.SetPageBoxes(crop: new PdfPageBox(60, 60, page.WidthInPoints - 60, page.HeightInPoints - 60));
        return doc.ToByteArray();
    }

    // A self-signed certificate for the demonstration. Viewers report it as untrusted; use a real certificate.
    private static X509Certificate2 CreateDemoCertificate()
    {
        using var rsa = RSA.Create(2048);
        var request = new CertificateRequest("CN=TrinePDF Sample Signer", rsa, HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, critical: true));
        return request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5), DateTimeOffset.UtcNow.AddYears(1));
    }
}
