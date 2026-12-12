// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Html;

namespace TrinePDF.Examples;

/// <summary>
/// Converts HTML forms with Chromium into fillable PDFs with generated form scripts: an invoice whose line amounts,
/// subtotal, VAT and total are calculated fields (<c>data-calc</c>, <c>data-format</c>), and a form whose fields are
/// validated from their HTML attributes. Requires the TrinePDF.Html package.
/// </summary>
public static class HtmlCalculatedInvoice
{
    /// <summary>The invoice page: quantity times price per line, a subtotal, 15% VAT and a total, in rand.</summary>
    public const string InvoiceHtml = """
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="UTF-8">
          <style>
            body { font-family: Arial, sans-serif; color: #222; }
            h1 { color: #185744; }
            table { border-collapse: collapse; }
            th { text-align: left; border-bottom: 2px solid #185744; }
            td, th { padding: 6px 10px; }
            input { font-size: 13px; width: 110px; border: 1px solid #889; border-radius: 3px; padding: 3px; }
            input[readonly], .calc { background: #eef3f1; }
            .sum td { border-top: 1px solid #889; font-weight: bold; }
          </style>
        </head>
        <body>
          <h1>Invoice</h1>
          <p>Change a quantity or a price: the amounts, the VAT and the total are calculated by the PDF viewer.</p>
          <form id="invoice">
            <table>
              <tr><th>Item</th><th>Quantity</th><th>Unit price</th><th>Amount</th></tr>
              <tr><td>Design</td>
                  <td><input name="qty1" type="number" min="0" value="2"></td>
                  <td><input name="price1" type="number" min="0" step="0.01" value="1500" data-format="currency:R "></td>
                  <td><input class="calc" name="line1" data-calc="qty1 * price1" data-format="currency:R "></td></tr>
              <tr><td>Hosting (months)</td>
                  <td><input name="qty2" type="number" min="0" value="12"></td>
                  <td><input name="price2" type="number" min="0" step="0.01" value="99.50" data-format="currency:R "></td>
                  <td><input class="calc" name="line2" data-calc="qty2 * price2" data-format="currency:R "></td></tr>
              <tr><td>Support (hours)</td>
                  <td><input name="qty3" type="number" min="0" value="0"></td>
                  <td><input name="price3" type="number" min="0" step="0.01" value="450" data-format="currency:R "></td>
                  <td><input class="calc" name="line3" data-calc="qty3 * price3" data-format="currency:R "></td></tr>
              <tr class="sum"><td colspan="3">Subtotal</td>
                  <td><input class="calc" name="subtotal" data-calc="sum(line1, line2, line3)" data-format="currency:R "></td></tr>
              <tr><td colspan="3">VAT (15%)</td>
                  <td><input class="calc" name="vat" data-calc="round(subtotal * 0.15, 2)" data-format="currency:R "></td></tr>
              <tr class="sum"><td colspan="3">Total</td>
                  <td><input class="calc" name="total" data-calc="subtotal + vat" data-format="currency:R "></td></tr>
            </table>
          </form>
        </body>
        </html>
        """;

    /// <summary>A form whose fields are validated and formatted from their HTML attributes.</summary>
    public const string ValidationHtml = """
        <!DOCTYPE html>
        <html lang="en">
        <head>
          <meta charset="UTF-8">
          <style>
            body { font-family: Arial, sans-serif; color: #222; }
            h1 { color: #185744; }
            label { display: inline-block; width: 150px; }
            p { margin: 10px 0; }
            input { font-size: 13px; width: 220px; border: 1px solid #889; border-radius: 3px; padding: 3px; }
            small { color: #667; }
          </style>
        </head>
        <body>
          <h1>Registration</h1>
          <form>
            <p><label for="name">Name</label><input id="name" name="name" required> <small>required</small></p>
            <p><label for="code">Member code</label><input id="code" name="code" pattern="[A-Z]{3}-\d{4}"
                   placeholder="ABC-1234"> <small>pattern</small></p>
            <p><label for="age">Age</label><input id="age" name="age" type="number" min="18" max="120">
               <small>18 to 120</small></p>
            <p><label for="fee">Fee</label><input id="fee" name="fee" type="number" step="0.01" value="250">
               <small>two decimals</small></p>
            <p><label for="email">E-mail</label><input id="email" name="email" type="email"></p>
            <p><label for="site">Web site</label><input id="site" name="site" type="url"></p>
            <p><label for="phone">Telephone</label><input id="phone" name="phone" type="tel"></p>
            <p><label for="start">Start date</label><input id="start" name="start" type="date" min="2026-01-01"
                   max="2027-12-31" value="2026-12-10"> <small>date picker in Acrobat</small></p>
            <p><label for="at">Time</label><input id="at" name="at" type="time" value="09:30"></p>
            <p><label for="when">Appointment</label><input id="when" name="when" type="datetime-local"></p>
            <p><label for="month">Month</label><input id="month" name="month" type="month"></p>
          </form>
        </body>
        </html>
        """;

    /// <summary>Runs the example and writes html_calculated_invoice.pdf and html_validated_form.pdf.</summary>
    public static async Task RunAsync()
    {
        Console.WriteLine("=== HTML to PDF: calculated invoice and validated form ===");
        var invoicePath = Path.Combine(AppContext.BaseDirectory, "html_calculated_invoice.pdf");
        var formPath = Path.Combine(AppContext.BaseDirectory, "html_validated_form.pdf");
        await WriteAsync(invoicePath, formPath);
        Console.WriteLine($"  Saved to: {invoicePath}");
        Console.WriteLine($"  Saved to: {formPath}");
    }

    /// <summary>Converts the invoice to <paramref name="invoicePath"/> and the validated form to
    /// <paramref name="formPath"/>.</summary>
    public static async Task WriteAsync(string invoicePath, string formPath)
    {
        await using var converter = new HtmlToPdfConverter();
        await converter.ConvertToFileAsync(InvoiceHtml, invoicePath, new HtmlPdfOptions
        {
            Title = "Invoice",
            Forms = new HtmlFormOptions
            {
                // Calculated fields and formats; the page's own JavaScript is never copied.
                Scripts = HtmlFormScripts.Calculations,
                ThousandsSeparator = true,
                Warning = message => Console.WriteLine($"  Warning: {message}")
            }
        });
        await converter.ConvertToFileAsync(ValidationHtml, formPath, new HtmlPdfOptions
        {
            Title = "Registration",
            Forms = new HtmlFormOptions
            {
                Scripts = HtmlFormScripts.Validation,
                DateFormat = "dd/mm/yyyy",
                Warning = message => Console.WriteLine($"  Warning: {message}")
            }
        });
    }
}
