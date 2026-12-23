// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Colors;
using TrinePDF.Forms;
using TrinePDF.Html;

namespace TrinePDF.Examples;

/// <summary>
/// Converts an HTML form with file inputs and turns each one into a push button that opens an upload page, since PDF
/// viewers cannot upload files. Shows the three URL sources (the input's data-upload-url, the FileUploadUrl template
/// and the form's action), captions from labels, a rounded button style, and a long caption that grows its button.
/// Requires the TrinePDF.Html package.
/// </summary>
public static class FileUploadButtons
{
    /// <summary>Runs the example and writes file_upload_buttons.pdf.</summary>
    public static async Task RunAsync()
    {
        Console.WriteLine("=== HTML to PDF: file upload buttons ===");

        const string html = """
            <!DOCTYPE html>
            <html lang="en">
            <body style="font-family: Arial, sans-serif; color: #222">
              <h1 style="color: #185744">Supporting documents</h1>
              <p>PDF viewers cannot upload files. Each button below opens a page where the file can be uploaded.</p>
              <form name="claim" action="https://example.com/claims/upload" method="post">
                <p><label for="id">Identity document</label><br>
                   <input id="id" type="file" name="identity" accept=".pdf,.jpg"
                          data-upload-url="https://example.com/identity-upload"></p>
                <p><label for="proof">Proof of address</label><br>
                   <input id="proof" type="file" name="proof" multiple style="width: 320px"></p>
                <p><input type="file" name="other" data-upload-label="Upload any other document for this claim"
                          style="width: 160px"></p>
                <p>Policy number <input name="policy"></p>
              </form>
            </body>
            </html>
            """;

        var forms = new HtmlFormOptions
        {
            FileInputs = HtmlFileInputMode.LinkButton,
            // Used for inputs without data-upload-url; {form} and {name} are replaced and URL-encoded.
            FileUploadUrl = "https://example.com/upload?form={form}&field={name}",
            FileUploadIncludeHints = true,
            // Upload and submit buttons may only go here (https by default; http and mailto are opt-in).
            AllowedActionUrls = ["https://example.com"],
            Warning = message => Console.WriteLine($"  Warning: {message}"),
        };
        forms.FileUploadButton.CornerRadius = 6;
        forms.FileUploadButton.Bold = true;
        forms.FileUploadButton.Normal = new HtmlButtonColors
        {
            Face = PdfColor.RGB(24, 87, 68), Border = PdfColor.RGB(16, 60, 47), Text = PdfColor.RGB(255, 255, 255),
        };
        forms.FileUploadButton.CaptionOverflow = CaptionOverflow.Grow;

        var outputPath = Path.Combine(AppContext.BaseDirectory, "file_upload_buttons.pdf");
        await using var converter = new HtmlToPdfConverter();
        await converter.ConvertToFileAsync(html, outputPath, new HtmlPdfOptions
        {
            Title = "Supporting documents",
            Forms = forms,
        });

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
