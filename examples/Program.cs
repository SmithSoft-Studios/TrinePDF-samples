// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
// Runs the examples by name:
//   dotnet run --project examples                 lists them
//   dotnet run --project examples -- table        runs one
//   dotnet run --project examples -- all          runs every example that needs no browser
// Each example writes its files next to the built program and prints the path.
using TrinePDF.Examples;

// Without a key every feature works and the output carries an "unlicensed" notice. Set your key in the
// TRINEPDF_LICENSE_KEY environment variable, or call TrinePdfLicense.SetKey(...) here. Never put a key in source control.

var examples = new Dictionary<string, Example>(StringComparer.OrdinalIgnoreCase)
{
    ["hello-world"] = new("One page, one line of text", Sync(HelloWorld.Run), false),
    ["table"] = new("Tables: column widths, spans, styles, repeated headers", Sync(TableExample.Run), false),
    ["headers-footers"] = new("A header and a footer on every page, with page numbers", Sync(HeadersAndFooters.Run), false),
    ["barcodes"] = new("1D and 2D barcodes", Sync(BarcodeGeneration.Run), false),
    ["charts"] = new("Bar, line and pie charts", Sync(ChartingExample.Run), false),
    ["forms"] = new("Fillable form fields", Sync(InteractiveForms.Run), false),
    ["html-inline"] = new("HTML drawn onto a page, without a browser", Sync(InlineHtml.Run), false),
    ["markdown"] = new("Markdown to PDF, ending with a Mermaid diagram through headless Chromium", Sync(MarkdownToPdfExample.Run), true),
    ["markdown-features"] = new("Every Markdown element, with a chart TrinePDF drew as the picture, in two house styles", Sync(MarkdownFeaturesExample.Run), false),
    ["markdown-notes"] = new("Linked notes with [[wikilinks]] and #tags in one PDF that opens with a clickable knowledge graph", Sync(MarkdownNotesExample.Run), false),
    ["markdown-mermaid"] = new("Mermaid diagrams in Markdown: every diagram type, themes and the hand-drawn look", Sync(MarkdownMermaidExample.Run), true),
    ["markdown-diagrams"] = new("PlantUML, Graphviz and more in Markdown, drawn by a Kroki server (needs network)", Sync(MarkdownDiagramsExample.Run), false),
    ["markdown-markmap"] = new("Markdown through your own HTML template: styled callouts, a Markmap mind map, Graphviz in the browser", MarkdownMarkmapExample.RunAsync, true),
    ["html-to-pdf"] = new("Full HTML and CSS to PDF through headless Chromium", HtmlToPdf.RunAsync, true),
    ["html-invoice"] = new("An HTML form turned into a fillable PDF invoice that adds itself up", HtmlCalculatedInvoice.RunAsync, true),
    ["text-extraction"] = new("Read text back out of a PDF, with positions", Sync(TextExtractionExample.Run), false),
    ["region-text"] = new("Read the text inside a chosen rectangle of a page", Sync(RegionTextExample.Run), false),
    ["call-log"] = new("A 20-page landscape call log table", Sync(CallLogReport.Run), false),
    ["call-log-numbers"] = new("Every phone number read back out of the 20-page call log", Sync(CallLogNumberExtraction.Run), false),
    ["page-to-image"] = new("Draw a page as a PNG or JPEG", Sync(PageToImageExample.Run), false),
    ["split-merge"] = new("Split a PDF and merge PDFs", Sync(SplitMergeExample.Run), false),
    ["optimize"] = new("Make an existing PDF smaller: three profiles compared", Sync(OptimizeExample.Run), false),
    ["pdf-formats"] = new("One document saved as PDF, PDF/A-1b, PDF/A-2b and PDF/A-3b", Sync(PdfFormatsExample.Run), false),
    ["pdfa"] = new("PDF/A output", Sync(PdfACompliance.Run), false),
    ["pdfua"] = new("Tagged, accessible PDF (PDF/UA)", Sync(PdfUaExample.Run), false),
    ["encrypted"] = new("Passwords and permissions", Sync(EncryptedPdf.Run), false),
    ["signature"] = new("A digital signature (experimental)", Sync(DigitalSignatureExample.Run), false),
    ["certificate"] = new("A certificate: gradient frame, guilloche rosettes, a seal with text on a circle", Sync(CertificateExample.Run), false),
    ["generative-art"] = new("Three full-page pieces of seeded generative art", Sync(GenerativeArtExample.Run), false),
    ["font-specimen"] = new("A type specimen of the 14 standard fonts, sizes, spacing and outline text", Sync(FontSpecimenExample.Run), false),
    ["multilingual"] = new("Hello, world in many scripts, with fonts found on this machine", Sync(MultilingualExample.Run), false),
    ["calendar-2027"] = new("A 2027 wall calendar with South African public holidays", Sync(Calendar2027Example.Run), false),
};

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run --project examples -- <name> | all\n");
    foreach (var (name, example) in examples)
        Console.WriteLine($"  {name,-18} {example.About}{(example.NeedsBrowser ? " (downloads Chromium on first run)" : "")}");
    return 0;
}

bool all = args[0].Equals("all", StringComparison.OrdinalIgnoreCase);
var chosen = all ? examples.Where(e => !e.Value.NeedsBrowser).Select(e => e.Key).ToArray() : args;
foreach (string name in chosen)
{
    if (!examples.TryGetValue(name, out var example))
    {
        Console.Error.WriteLine($"No example called '{name}'. Run without arguments for the list.");
        return 1;
    }
    await example.Run();
}
if (all)
    Console.WriteLine("\nNot run (they download Chromium on first run; name them to run them): "
        + string.Join(", ", examples.Where(e => e.Value.NeedsBrowser).Select(e => e.Key)));
return 0;

static Func<Task> Sync(Action run) => () => { run(); return Task.CompletedTask; };

internal sealed record Example(string About, Func<Task> Run, bool NeedsBrowser);
