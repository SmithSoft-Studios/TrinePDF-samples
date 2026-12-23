// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
// Runs the examples by name:
//   dotnet run --project examples                 lists them, by subject
//   dotnet run --project examples -- table        runs one (or several: table charts barcodes)
//   dotnet run --project examples -- all          runs every example that needs no browser
// Each example writes its files next to the built program and prints the path.
using TrinePDF.Examples;

// Without a key every feature works and the output carries an "unlicensed" notice. Set your key in the
// TRINEPDF_LICENSE_KEY environment variable, or call TrinePdfLicense.SetKey(...) here. Never put a key in source control.

Example[] examples =
[
    // Start here
    new("hello-world", "Start here", "One page, one line of text", Sync(HelloWorld.Run), false),
    new("text-layout", "Start here", "Cell, MultiCell and Write: alignment, borders, fills, mixed styles", Sync(TextLayout.Run), false),
    // Text and fonts
    new("custom-font", "Text and fonts", "Your own TrueType font: regular, bold and italic", Sync(CustomFontExample.Run), false),
    new("system-fonts", "Text and fonts", "List the fonts installed on this machine", Sync(SystemFontDiscoveryExample.Run), false),
    new("font-specimen", "Text and fonts", "A type specimen: standard fonts, Symbol and ZapfDingbats, spacing, outline text", Sync(FontSpecimenExample.Run), false),
    new("multilingual", "Text and fonts", "Hello, world in 33 languages and 25 scripts, with fonts found on this machine", Sync(MultilingualExample.Run), false),
    new("rtl", "Text and fonts", "Right-to-left text: Arabic and Hebrew", Sync(RtlText.Run), false),
    new("cjk", "Text and fonts", "Chinese, Japanese and Korean text", Sync(CjkText.Run), false),
    new("hyphenation", "Text and fonts", "Automatic hyphenation in narrow columns", Sync(HyphenationExample.Run), false),
    new("text-render-modes", "Text and fonts", "Fill, stroke, fill and stroke, and invisible text", Sync(TextRenderModesExample.Run), false),
    // Layout
    new("headers-footers", "Layout", "A header and a footer on every page, with page numbers", Sync(HeadersAndFooters.Run), false),
    new("columns", "Layout", "A two-column newsletter", Sync(MultiColumnLayout.Run), false),
    new("flow-document", "Layout", "Automatic layout: sections, paragraphs, styled runs, tables, page breaks", Sync(FlowDocumentExample.Run), false),
    new("exclusion-zones", "Layout", "Regions of the page that text flows around", Sync(ExclusionZoneExample.Run), false),
    new("savepoints", "Layout", "Save the document state, change it, then go back", Sync(SavepointExample.Run), false),
    new("form-xobject", "Layout", "A reusable page template drawn on every page", Sync(FormXObjectExample.Run), false),
    // Tables, lists, charts and barcodes
    new("table", "Tables, lists, charts and barcodes", "Tables: column widths, spans, styles, repeated headers", Sync(TableExample.Run), false),
    new("lists", "Tables, lists, charts and barcodes", "Ordered, unordered and nested lists with eight marker types", Sync(ListsExample.Run), false),
    new("charts", "Tables, lists, charts and barcodes", "Bar, line and pie charts", Sync(ChartingExample.Run), false),
    new("barcodes", "Tables, lists, charts and barcodes", "1D and 2D barcodes", Sync(BarcodeGeneration.Run), false),
    new("call-log", "Tables, lists, charts and barcodes", "A 20-page landscape call log table", Sync(CallLogReport.Run), false),
    // Graphics, images and colour
    new("shapes", "Graphics, images and colour", "Lines, rectangles, circles, ellipses and polygons", Sync(DrawingShapes.Run), false),
    new("xgraphics", "Graphics, images and colour", "The XGraphics drawing surface: pens, brushes, paths, transforms", Sync(XGraphicsExample.Run), false),
    new("images", "Graphics, images and colour", "PNG and SVG images", Sync(ImageEmbed.Run), false),
    new("colors", "Graphics, images and colour", "RGB and CMYK text, line and fill colours", Sync(ColorsAndStyles.Run), false),
    new("gradients", "Graphics, images and colour", "Linear and radial gradients", Sync(ColorGradients.Run), false),
    new("spot-colors", "Graphics, images and colour", "Named spot colours with CMYK fallbacks", Sync(SpotColorsExample.Run), false),
    new("transparency", "Graphics, images and colour", "Transparency and blend modes", Sync(Transparency.Run), false),
    new("clipping", "Graphics, images and colour", "Rectangular and circular clipping", Sync(ClippingPaths.Run), false),
    new("transformations", "Graphics, images and colour", "Rotated and scaled drawing: a diagonal watermark", Sync(GraphicTransformations.Run), false),
    new("certificate", "Graphics, images and colour", "A certificate: gradient frame, guilloche rosettes, a seal with text on a circle", Sync(CertificateExample.Run), false),
    new("generative-art", "Graphics, images and colour", "Three full-page pieces of seeded generative art", Sync(GenerativeArtExample.Run), false),
    new("calendar-2027", "Graphics, images and colour", "A 2027 wall calendar with South African public holidays", Sync(Calendar2027Example.Run), false),
    // Navigation, layers and attachments
    new("bookmarks-links", "Navigation, layers and attachments", "Bookmarks, and links to a web page and to another page", Sync(BookmarksAndLinks.Run), false),
    new("table-of-contents", "Navigation, layers and attachments", "A table of contents with dot leaders and links", Sync(TableOfContents.Run), false),
    new("layers", "Navigation, layers and attachments", "Layers a reader can switch on and off", Sync(PdfLayers.Run), false),
    new("layer-visibility", "Navigation, layers and attachments", "Layers shown only when printed, or only on screen", Sync(LayerVisibilityExample.Run), false),
    new("attachments", "Navigation, layers and attachments", "Files attached to the PDF: CSV, JSON and text", Sync(FileAttachmentsExample.Run), false),
    new("stamps", "Navigation, layers and attachments", "Stamp annotations and an attached file", Sync(StampAndAttachExample.Run), false),
    // Forms
    new("forms", "Forms", "Fillable form fields", Sync(InteractiveForms.Run), false),
    new("styled-forms", "Forms", "Every field type, styled, with actions and submit and reset buttons", Sync(StyledFormsExample.Run), false),
    new("html-form-fields", "Forms", "Inline-HTML form controls turned into PDF form fields", Sync(HtmlFormConversionExample.Run), false),
    new("html-fillable-form", "Forms", "An HTML form printed by Chromium, with its controls made fillable", HtmlFillableForm.RunAsync, true),
    new("html-invoice", "Forms", "An HTML form turned into a fillable PDF invoice that adds itself up", HtmlCalculatedInvoice.RunAsync, true),
    new("file-upload-buttons", "Forms", "HTML file inputs turned into buttons that open an upload page", FileUploadButtons.RunAsync, true),
    // HTML
    new("html-inline", "HTML", "HTML drawn onto a page, without a browser", Sync(InlineHtml.Run), false),
    new("html-worker", "HTML", "The lightweight HTML worker", Sync(HtmlWorkerExample.Run), false),
    new("html-to-pdf", "HTML", "Full HTML and CSS to PDF through headless Chromium", HtmlToPdf.RunAsync, true),
    new("html-page-sizes", "HTML", "One HTML document with pages of different sizes and orientations", () => HtmlMixedPageSizes.RunAsync(), true),
    // Markdown
    new("markdown", "Markdown", "Markdown to PDF, ending with a Mermaid diagram through headless Chromium", Sync(MarkdownToPdfExample.Run), true),
    new("markdown-features", "Markdown", "Every Markdown element, with a chart TrinePDF drew as the picture, in two house styles", Sync(MarkdownFeaturesExample.Run), false),
    new("markdown-notes", "Markdown", "Linked notes with [[wikilinks]] and #tags, opening with a clickable knowledge graph", Sync(MarkdownNotesExample.Run), false),
    new("markdown-mermaid", "Markdown", "Mermaid diagrams in Markdown: every diagram type, themes and the hand-drawn look", Sync(MarkdownMermaidExample.Run), true),
    new("markdown-diagrams", "Markdown", "PlantUML, Graphviz and more in Markdown, drawn by a Kroki server (needs network)", Sync(MarkdownDiagramsExample.Run), false),
    new("markdown-markmap", "Markdown", "Markdown through your own HTML template: callouts, a Markmap mind map, Graphviz", MarkdownMarkmapExample.RunAsync, true),
    new("markdown-pipeline", "Markdown", "The two stages: Markdown to HTML, then HTML to PDF, each usable alone", Sync(MarkdownPipelineExample.Run), true),
    // Composing one PDF from several sources
    new("composed-statement", "Composing one PDF from several sources", "Sections with their own page size, numbering, headers and footers", ComposedStatement.RunAsync, true),
    new("composed-from-json", "Composing one PDF from several sources", "The same kind of statement, described in a JSON file", CompositionFromJson.RunAsync, true),
    new("composed-encrypted-signed", "Composing one PDF from several sources", "An HTML letter, a fillable form and a PDF in one pack, then protected", ComposedEncryptedSigned.RunAsync, true),
    new("composed-cropped-pages", "Composing one PDF from several sources", "An HTML cover with an existing PDF whose pages are cropped", () => ComposedCroppedPages.RunAsync(), true),
    // Read and extract
    new("pdf-reader", "Read and extract", "Open a PDF: version, pages, encryption, text with positions and fonts", Sync(PdfReaderExample.Run), false),
    new("text-extraction", "Read and extract", "Read text back out of a PDF, with positions", Sync(TextExtractionExample.Run), false),
    new("region-text", "Read and extract", "Read the text inside a chosen rectangle of a page", Sync(RegionTextExample.Run), false),
    new("call-log-numbers", "Read and extract", "Every phone number read back out of the 20-page call log", Sync(CallLogNumberExtraction.Run), false),
    new("page-to-image", "Read and extract", "Draw a page as a PNG or JPEG", Sync(PageToImageExample.Run), false),
    // Pages, split, merge and size
    new("page-manipulation", "Pages, split, merge and size", "Move, delete and copy pages", Sync(PageManipulation.Run), false),
    new("split-merge", "Pages, split, merge and size", "Split a PDF and merge PDFs", Sync(SplitMergeExample.Run), false),
    new("optimize", "Pages, split, merge and size", "Make an existing PDF smaller: three profiles compared", Sync(OptimizeExample.Run), false),
    new("resource-sharing", "Pages, split, merge and size", "One image on many pages stored once, and the speed or size preference", Sync(ResourceOptimizationExample.Run), false),
    new("grayscale", "Pages, split, merge and size", "Convert a colour PDF to greyscale", Sync(ColorSpaceConversionExample.Run), false),
    // Standards, security and signatures
    new("pdf-formats", "Standards, security and signatures", "One document saved as PDF, PDF/A-1b, PDF/A-2b and PDF/A-3b", Sync(PdfFormatsExample.Run), false),
    new("pdfa", "Standards, security and signatures", "PDF/A output", Sync(PdfACompliance.Run), false),
    new("pdfua", "Standards, security and signatures", "Tagged, accessible PDF (PDF/UA)", Sync(PdfUaExample.Run), false),
    new("encrypted", "Standards, security and signatures", "Passwords and permissions", Sync(EncryptedPdf.Run), false),
    new("signature", "Standards, security and signatures", "A digital signature (experimental: check the result in your recipients' viewers)", Sync(DigitalSignatureExample.Run), false),
];
var byName = examples.ToDictionary(e => e.Name, StringComparer.OrdinalIgnoreCase);

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run --project examples -- <name> [<name> ...] | all");
    foreach (var group in examples.GroupBy(e => e.Group))
    {
        Console.WriteLine($"\n{group.Key}");
        foreach (var example in group)
            Console.WriteLine($"  {example.Name,-26} {example.About}{(example.NeedsBrowser ? " (downloads Chromium on first run)" : "")}");
    }
    Console.WriteLine("\nFull documentation and the API reference: https://licensehub.smithsoft.co.za/register");
    return 0;
}

bool all = args[0].Equals("all", StringComparison.OrdinalIgnoreCase);
var chosen = all ? examples.Where(e => !e.NeedsBrowser).Select(e => e.Name).ToArray() : args;
foreach (string name in chosen)
{
    if (!byName.TryGetValue(name, out var example))
    {
        Console.Error.WriteLine($"No example called '{name}'. Run without arguments for the list.");
        return 1;
    }
    await example.Run();
}
if (all)
    Console.WriteLine("\nNot run (they download Chromium on first run; name them to run them): "
        + string.Join(", ", examples.Where(e => e.NeedsBrowser).Select(e => e.Name)));
return 0;

static Func<Task> Sync(Action run) => () => { run(); return Task.CompletedTask; };

internal sealed record Example(string Name, string Group, string About, Func<Task> Run, bool NeedsBrowser);
