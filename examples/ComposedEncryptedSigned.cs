// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using TrinePDF.Core;
using TrinePDF.Encryption;
using TrinePDF.Html;
using TrinePDF.Html.Composition;

namespace TrinePDF.Examples;

/// <summary>
/// Composes an application pack from an HTML letter, an HTML form with fillable fields and an existing PDF, then
/// encrypts it with an owner password only (so it opens without a prompt and Microsoft Edge still shows the fields)
/// and signs it with a visible signature drawn on the last page. The owner password and the signing certificate come
/// from a credentials provider, asked only when they are needed. Requires the TrinePDF.Html package.
/// </summary>
public static class ComposedEncryptedSigned
{
    /// <summary>Runs the example and writes composed_encrypted_signed.pdf.</summary>
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Composing documents: encrypted and signed ===");

        using var certificate = CreateDemoCertificate();

        // Asked only when a secret is needed. A real application would read a vault or a certificate store.
        var credentials = CompositionCredentials.FromFunction((request, _) => ValueTask.FromResult<PdfCredential?>(
            request.Kind switch
            {
                CredentialKind.OutputOwner => PdfCredential.FromPassword("sample-owner-password"),
                CredentialKind.SigningCertificate => PdfCredential.FromCertificate(certificate),
                _ => null,
            }));

        var composition = new PdfComposition
        {
            Sections =
            [
                HtmlSection.FromHtml(Page("Your application", "<p>Thank you for applying. Please complete the form "
                        + "on the next page, save the file and send it back to us.</p>"))
                    with { Name = "letter", Bookmark = "Letter" },
                HtmlSection.FromHtml(Page("Application form", Form), new HtmlPdfOptions
                    {
                        Forms = new HtmlFormOptions { Warning = message => Console.WriteLine($"  Warning: {message}") },
                    })
                    with { Name = "form", Bookmark = "Application form" },
                PdfSection.FromBytes(Terms()) with { Name = "terms", Bookmark = "Terms" },
            ],
            Credentials = credentials,
            Output = new CompositionOutput
            {
                Title = "Application pack",
                Author = "TrinePDF samples",
                DocumentFurniture = new HtmlPageFurniture
                {
                    Rules =
                    [
                        new(HtmlPageSelection.All, Footer: HtmlFurnitureContent.Replace(
                            "<div style='text-align:center'>Page <span class='documentPageNumber'></span> of "
                            + "<span class='documentTotalPages'></span></div>")),
                    ],
                },
                // No user password: the file opens without a prompt, and the permissions still apply.
                // The owner password is asked for under the key "output.owner".
                Security = new PdfProtectionSettings
                {
                    Algorithm = EncryptionAlgorithm.AES_256,
                    Permissions = PdfPermissions.AllowPrint | PdfPermissions.AllowFillForms
                        | PdfPermissions.AllowAccessibility,
                },
                Signing = new CompositionSigning
                {
                    Reason = "Issued by the applications office",
                    Location = "Cape Town",
                    Appearance = new CompositionSignatureAppearance
                    {
                        Page = SignaturePage.Last,
                        X = 320, Y = 650, Width = 230, Height = 70,
                        Labels = ["Applications office"],
                        DrawOnPage = true,
                    },
                },
            },
            Progress = new Progress<CompositionProgress>(p =>
                Console.WriteLine($"  {p.Stage} {p.SectionName ?? "document"} ({p.SectionsDone}/{p.SectionCount})")),
        };

        var outputPath = Path.Combine(AppContext.BaseDirectory, "composed_encrypted_signed.pdf");
        await using var composer = new PdfComposer();
        var report = await composer.ComposeToFileAsync(composition, outputPath);

        foreach (var section in report.Sections)
            Console.WriteLine($"  {section.Name}: first page {section.FirstPage}, {section.PageCount} page(s), "
                + $"{section.FieldCount} field(s)");
        Console.WriteLine($"  Encrypted: {report.Encrypted}, signed: {report.Signed}, {report.OutputSize:N0} bytes");
        foreach (var warning in report.Warnings)
            Console.WriteLine($"  Warning: {warning}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    private const string Form = """
        <form action="https://example.com/apply" method="post" style="font-size:14px">
          <p><label for="name" style="display:inline-block;width:120px">Full name</label>
             <input id="name" name="name" style="width:260px"></p>
          <p><label for="email" style="display:inline-block;width:120px">Email</label>
             <input id="email" type="email" name="email" style="width:260px"></p>
          <p><label style="display:inline-block;width:120px"></label>
             <input type="checkbox" name="terms" value="accepted"> I accept the terms</p>
        </form>
        """;

    private static string Page(string title, string body)
        => $"<!doctype html><html><body style='font-family:Arial,sans-serif'><h1>{title}</h1>{body}</body></html>";

    private static byte[] Terms()
    {
        using var doc = new PdfDocument();
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetXY(20, 30);
        doc.Cell(0, 10, "Terms and conditions");
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetXY(20, 45);
        doc.MultiCell(170, 6, "These terms are an existing PDF. The visible signature is drawn at the foot of this page.");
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
