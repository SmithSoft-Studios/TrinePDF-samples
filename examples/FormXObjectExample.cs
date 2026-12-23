// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates Form XObjects for reusable page templates.
/// </summary>
public static class FormXObjectExample
{
    public static void Run()
    {
        Console.WriteLine("=== Form XObject Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);

        // Create a reusable template (Form XObject)
        var builder = doc.CreateFormXObject(50, 20);
        builder.AddText("COMPANY CONFIDENTIAL", 0, 5, "Helvetica", 10);
        var template = builder.Build();

        // Place the template on multiple pages
        for (int i = 1; i <= 3; i++)
        {
            doc.AddPage();
            doc.SetFont("Helvetica", FontStyle.Bold, 16);
            doc.Cell(0, 10, $"Page {i}", newLine: true, align: TextAlign.Center);

            // Place template as header
            doc.DrawFormXObject(template, 130, 5);
        }

        var outputPath = Path.Combine(AppContext.BaseDirectory, "form_xobject.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Generated {doc.Pages.Count} page(s) with reusable template");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
