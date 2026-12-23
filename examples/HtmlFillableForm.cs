// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Html;

namespace TrinePDF.Examples;

/// <summary>
/// Converts an HTML form with Chromium and turns its controls into fillable PDF form fields, placed where the
/// controls were printed and styled like them. Requires the TrinePDF.Html package.
/// </summary>
public static class HtmlFillableForm
{
    /// <summary>Runs the example and writes html_fillable_form.pdf.</summary>
    public static async Task RunAsync()
    {
        Console.WriteLine("=== HTML to PDF: fillable form ===");

        const string html = """
            <!DOCTYPE html>
            <html lang="en">
            <head>
              <meta charset="UTF-8">
              <style>
                body { font-family: Arial, sans-serif; color: #222; }
                h1 { color: #185744; }
                label { display: inline-block; width: 140px; }
                p { margin: 10px 0; }
                input, select, textarea { font-size: 14px; border: 1px solid #889; border-radius: 3px;
                                          background: #f6f8ff; padding: 3px; }
                input[type=text], input[type=email], select { width: 260px; }
                textarea { width: 400px; height: 80px; }
                button { font-size: 14px; padding: 4px 14px; background: #185744; color: white; border: 0; }
              </style>
            </head>
            <body>
              <h1>Membership application</h1>
              <p>Fill in this form in any PDF viewer, save it and send it back. Each control below is a real PDF form field,
                 placed where the browser printed it and styled like it.</p>
              <form action="https://example.com/apply" method="post">
                <p><label for="name">Full name</label><input id="name" type="text" name="name" required></p>
                <p><label for="email">Email</label><input id="email" type="email" name="email"
                       placeholder="you@example.com"></p>
                <p><label for="plan">Plan</label><select id="plan" name="plan">
                  <option value="basic">Basic</option><option value="pro" selected>Professional</option>
                </select></p>
                <p><label>Billing</label>
                  <input type="radio" name="billing" value="monthly" checked> Monthly
                  <input type="radio" name="billing" value="yearly"> Yearly</p>
                <p><label for="notes">Notes</label><textarea id="notes" name="notes"></textarea></p>
                <p><label></label><input type="checkbox" name="terms" value="accepted"> I accept the terms</p>
                <p><label></label><button type="submit">Apply</button> <button type="reset">Clear</button></p>
              </form>
            </body>
            </html>
            """;

        var outputPath = Path.Combine(AppContext.BaseDirectory, "html_fillable_form.pdf");
        await using var converter = new HtmlToPdfConverter();
        await converter.ConvertToFileAsync(html, outputPath, new HtmlPdfOptions
        {
            Title = "Membership application",
            Forms = new HtmlFormOptions { Warning = message => Console.WriteLine($"  Warning: {message}") }
        });

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
