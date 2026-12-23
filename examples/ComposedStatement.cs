// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Encryption;
using TrinePDF.Html;
using TrinePDF.Html.Composition;

namespace TrinePDF.Examples;

/// <summary>
/// Composes one PDF from sections with settings of their own: an A4 portrait cover left out of document numbering,
/// A4 landscape transactions with a header on their odd pages, a Letter invoice, and an existing PDF of terms. Every
/// numbered page shows its section and document page numbers in one footer, and the result is protected with an owner
/// password that allows printing. Requires the TrinePDF.Html package.
/// </summary>
public static class ComposedStatement
{
    private const string Footer = "<div style='text-align:center'>Page <span class='sectionPageNumber'></span> of "
        + "<span class='sectionTotalPages'></span> (<span class='sectionTitle'></span>) &middot; document "
        + "<span class='documentPageNumber'></span>/<span class='documentTotalPages'></span></div>";

    /// <summary>Runs the example and writes composed_statement.pdf.</summary>
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Composing documents ===");

        var composition = new PdfComposition
        {
            Sections =
            [
                HtmlSection.FromHtml(Page("Monthly statement", "<p>Account 1234, December 2026.</p>"),
                        new HtmlPdfOptions { MarginTop = 20, MarginBottom = 20, MarginLeft = 20, MarginRight = 20 })
                    with { Name = "cover", Bookmark = "Statement", CountInDocumentNumbering = false },
                HtmlSection.FromHtml(Page("Transactions", Transactions(120)), new HtmlPdfOptions
                    {
                        Orientation = PageOrientation.Landscape,
                        MarginTop = 10, MarginBottom = 10, MarginLeft = 10, MarginRight = 10,
                    })
                    with { Name = "transactions", Bookmark = "Transactions" },
                HtmlSection.FromHtml(Page("Invoice", "<p>Amount due: 1,250.00</p>"),
                        new HtmlPdfOptions { PageSize = PageSize.Letter })
                    with { Name = "invoice", Bookmark = "Invoice" },
                PdfSection.FromBytes(Terms()) with { Name = "terms", Bookmark = "Terms" },
            ],
            Output = new CompositionOutput
            {
                Title = "Monthly statement",
                Author = "TrinePDF samples",
                DocumentFurniture = new HtmlPageFurniture
                {
                    HeaderHeight = 12, FooterHeight = 12,
                    Rules =
                    [
                        new(HtmlPageSelection.All, Footer: HtmlFurnitureContent.Replace(Footer)),
                        new(HtmlPageSelection.Odd, Header: HtmlFurnitureContent.Replace(
                            "<div style='text-align:right'>Transactions (continued)</div>"))
                            { Sections = ["transactions"], Numbering = HtmlRuleNumbering.Section },
                    ],
                },
                Security = new PdfProtectionSettings
                {
                    Algorithm = EncryptionAlgorithm.AES_256,
                    OwnerPassword = "owner-password",
                    Permissions = PdfPermissions.AllowPrint | PdfPermissions.AllowAccessibility,
                },
            },
        };

        var outputPath = Path.Combine(AppContext.BaseDirectory, "composed_statement.pdf");
        await using var composer = new PdfComposer();
        var report = await composer.ComposeToFileAsync(composition, outputPath);

        foreach (var section in report.Sections)
            Console.WriteLine($"  {section.Name}: pages {section.FirstPage} to {section.FirstPage + section.PageCount - 1}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    private static string Page(string title, string body)
        => $"<!doctype html><html><body style='font-family:Arial,sans-serif'><h1>{title}</h1>{body}</body></html>";

    private static string Transactions(int rows)
        => "<table style='width:100%;border-collapse:collapse'>" + string.Concat(Enumerable.Range(1, rows).Select(i =>
            $"<tr><td>2026-12-{1 + i % 28:00}</td><td>Transaction {i}</td><td style='text-align:right'>{i * 3.5:F2}</td></tr>"))
            + "</table>";

    private static byte[] Terms()
    {
        using var doc = new PdfDocument();
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetXY(20, 30);
        doc.Cell(0, 10, "Terms and conditions");
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetXY(20, 45);
        doc.MultiCell(170, 6, "These terms are an existing PDF, included as it is with document page numbers added.");
        return doc.ToByteArray();
    }
}
