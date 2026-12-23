// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Html.Composition;
using TrinePDF.Markdown;

namespace TrinePDF.Examples;

/// <summary>
/// Composes a statement from the JSON definition file Composition/statement.json: an HTML cover left out of document
/// numbering, landscape HTML transactions, Markdown notes on Letter paper and an existing PDF, with section and
/// document page numbers in one footer file and AES-256 protection. The owner password is not stored in the file: its
/// "ownerPasswordFrom" reference is resolved by the Secrets callback. Requires the TrinePDF.Html and TrinePDF.Markdown
/// packages.
/// </summary>
public static class CompositionFromJson
{
    /// <summary>Runs the example and writes composition_from_json.pdf.</summary>
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Composing documents: JSON definition ===");

        string folder = Path.Combine(AppContext.BaseDirectory, "Composition");
        // The definition names terms.pdf, an existing PDF. This sample makes one next to the definition.
        File.WriteAllBytes(Path.Combine(folder, "terms.pdf"), Terms());

        // MarkdownComposition.Load reads definitions with "markdown" sections; PdfComposition.Load reads the rest.
        var composition = MarkdownComposition.Load(Path.Combine(folder, "statement.json"), new CompositionLoadOptions
        {
            // Resolves "ownerPasswordFrom" references that do not start with env:. Read a secret store here.
            Secrets = name => name == "statement-owner" ? "sample-owner-password" : null,
        });

        var outputPath = Path.Combine(AppContext.BaseDirectory, "composition_from_json.pdf");
        await using var composer = new PdfComposer();
        var report = await composer.ComposeToFileAsync(composition, outputPath);

        foreach (var section in report.Sections)
            Console.WriteLine($"  {section.Name}: pages {section.FirstPage} to {section.FirstPage + section.PageCount - 1}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    private static byte[] Terms()
    {
        using var doc = new PdfDocument();
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetXY(20, 30);
        doc.Cell(0, 10, "Terms and conditions");
        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetXY(20, 45);
        doc.MultiCell(170, 6, "These terms are an existing PDF, named in the definition file as a pdf section.");
        return doc.ToByteArray();
    }
}
