![TrinePDF](assets/banner.png)

# TrinePDF samples

**TrinePDF** is a PDF library for .NET 10 and later, from SmithSoft. It creates, reads, renders, splits and merges PDF
documents in managed C#: text, tables, images, barcodes, charts, forms, HTML and Markdown to PDF, encryption, PDF/A,
PDF/UA and more. The `trinepdf` command-line tool does the same jobs from a script, a CI pipeline or an AI agent.

This repository is where to start: **runnable code for every feature**, and the public place for **questions, bug
reports and ideas**. The library's source is maintained privately.

| | |
|---|---|
| **Website** | [trinepdf.smithsoft.co.za](https://trinepdf.smithsoft.co.za/): features, their limits and sample PDFs |
| **Licence key and full documentation** | [Register at LicenseHub](https://licensehub.smithsoft.co.za/register): the user guide, the API reference and your key |
| **Questions and bug reports** | [Issues](../../issues/new/choose) · [Discussions](../../discussions) · [SUPPORT.md](SUPPORT.md) |
| **Licence** | [trinepdf.smithsoft.co.za/license](https://trinepdf.smithsoft.co.za/license/). The HTML and Markdown add-on is described in the *License Keys* guide |

> **NuGet:** the packages are published with the 1.0.0 release. Until they are on
> [nuget.org](https://www.nuget.org/packages?q=TrinePDF), the projects here cannot restore.

## What is here

- **[Quickstarts](#quickstarts):** four small projects, one per package. Each makes a PDF, checks it and prints `OK`.
- **[Examples](#find-an-example):** 75 examples in one project, one file per subject, run by name.
- **[Command line](cli):** a walkthrough of the `trinepdf` tool in bash and PowerShell that makes its own inputs.

These show how to do something. The [documentation in LicenseHub](https://licensehub.smithsoft.co.za/register) says
why and what else is possible: every option, the limits of each feature, and the API reference.

## A first PDF

```bash
dotnet new console -n HelloPdf && cd HelloPdf
dotnet add package TrinePDF
```

```csharp
using TrinePDF.Core;

using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
doc.AddPage();
doc.SetFont("Helvetica", FontStyle.None, 16);
doc.Cell(0, 10, "Hello, World!", newLine: true, align: TextAlign.Center);
doc.Save("hello_world.pdf");
```

On Linux, also add the native parts that SkiaSharp and HarfBuzzSharp need:

```bash
dotnet add package SkiaSharp.NativeAssets.Linux.NoDependencies
dotnet add package HarfBuzzSharp.NativeAssets.Linux
```

## Which package?

| Package | For | Needs |
|---|---|---|
| `TrinePDF` | Creating, reading, rendering, splitting, merging, optimising, forms, PDF/A, PDF/UA, encryption | Nothing else |
| `TrinePDF.Html.Inline` | A piece of HTML drawn onto a page, without a browser | Nothing else |
| `TrinePDF.Markdown` | Markdown to PDF, without a browser (Mermaid diagrams use Chromium) | The HTML and Markdown add-on, for output without the notice |
| `TrinePDF.Html` | Full HTML and CSS to PDF through headless Chromium | The same add-on. Chromium is downloaded on first use |
| `TrinePDF.Cli` | The `trinepdf` command | Covered by the TrinePDF licence; converting HTML and Markdown needs the add-on |

## Run the samples

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). Clone this repository, then from its root:

```bash
dotnet run --project quickstarts/Quickstart.Core
dotnet run --project examples                 # lists the examples, by subject
dotnet run --project examples -- table        # runs one; name several to run several
dotnet run --project examples -- all          # runs every example that needs no browser
```

Each example writes its files next to the built program and prints the path. The projects take TrinePDF from NuGet:
the newest 1.x, set once in [`Directory.Build.props`](Directory.Build.props).

### Quickstarts

| Project | Package | What it does |
|---|---|---|
| [Quickstart.Core](quickstarts/Quickstart.Core/Program.cs) | `TrinePDF` | Text, a table and an image; reads the text back |
| [Quickstart.HtmlInline](quickstarts/Quickstart.HtmlInline/Program.cs) | `TrinePDF.Html.Inline` | A short piece of HTML drawn onto a page, without a browser |
| [Quickstart.Markdown](quickstarts/Quickstart.Markdown/Program.cs) | `TrinePDF.Markdown` | A Markdown heading and table to PDF |
| [Quickstart.Html](quickstarts/Quickstart.Html/Program.cs) | `TrinePDF.Html` | HTML and CSS to PDF through headless Chromium |

## Find an example

| I want to… | Look at |
|---|---|
| Write text, use my own fonts, other scripts | [Text and fonts](#text-and-fonts) |
| Lay out pages: headers, footers, columns, automatic flow | [Layout](#layout) |
| Make tables, lists, charts or barcodes | [Tables, lists, charts and barcodes](#tables-lists-charts-and-barcodes) |
| Draw shapes and images, use colour | [Graphics, images and colour](#graphics-images-and-colour) |
| Add bookmarks, links, a table of contents, layers or attachments | [Navigation, layers and attachments](#navigation-layers-and-attachments) |
| Make a fillable form | [Forms](#forms) |
| Turn HTML or Markdown into PDF | [HTML](#html), [Markdown](#markdown) |
| Build one PDF from HTML, Markdown and existing PDFs | [Composing one PDF from several sources](#composing-one-pdf-from-several-sources) |
| Read text, tables or images out of a PDF | [Read and extract](#read-and-extract) |
| Split, merge, reorder or shrink PDFs | [Pages, split, merge and size](#pages-split-merge-and-size) |
| Make PDF/A or accessible PDF, add passwords or a signature | [Standards, security and signatures](#standards-security-and-signatures) |
| Do any of these without writing code | [The command-line tool](#the-command-line-tool) |

Examples marked *(Chromium)* use headless Chromium, which is downloaded on first use; `all` leaves them out, so name
them to run them. Each subject names the guides in the documentation that cover it in full.

### Start here

In the documentation: Getting Started, Text Output.

| Name | What it shows |
|---|---|
| [`hello-world`](examples/HelloWorld.cs) | One page, one line of text |
| [`text-layout`](examples/TextLayout.cs) | Cell, MultiCell and Write: alignment, borders, fills, mixed styles |

### Text and fonts

In the documentation: Custom Fonts & Subsetting, System Fonts, CJK and RTL Text, Text Hyphenation.

| Name | What it shows |
|---|---|
| [`custom-font`](examples/CustomFontExample.cs) | Your own TrueType font: regular, bold and italic |
| [`system-fonts`](examples/SystemFontDiscoveryExample.cs) | List the fonts installed on this machine |
| [`font-specimen`](examples/FontSpecimenExample.cs) | A type specimen: standard fonts, Symbol and ZapfDingbats, spacing, outline text |
| [`multilingual`](examples/MultilingualExample.cs) | Hello, world in 33 languages and 25 scripts, with fonts found on this machine |
| [`rtl`](examples/RtlText.cs) | Right-to-left text: Arabic and Hebrew |
| [`cjk`](examples/CjkText.cs) | Chinese, Japanese and Korean text |
| [`hyphenation`](examples/HyphenationExample.cs) | Automatic hyphenation in narrow columns |
| [`text-render-modes`](examples/TextRenderModesExample.cs) | Fill, stroke, fill and stroke, and invisible text |

### Layout

In the documentation: Headers and Footers, Multi-Column Layout, Document Model (FlowDocument), Exclusion Zones.

| Name | What it shows |
|---|---|
| [`headers-footers`](examples/HeadersAndFooters.cs) | A header and a footer on every page, with page numbers |
| [`columns`](examples/MultiColumnLayout.cs) | A two-column newsletter |
| [`flow-document`](examples/FlowDocumentExample.cs) | Automatic layout: sections, paragraphs, styled runs, tables, page breaks |
| [`exclusion-zones`](examples/ExclusionZoneExample.cs) | Regions of the page that text flows around |
| [`savepoints`](examples/SavepointExample.cs) | Save the document state, change it, then go back |
| [`form-xobject`](examples/FormXObjectExample.cs) | A reusable page template drawn on every page |

### Tables, lists, charts and barcodes

In the documentation: Tables, Lists, Charting, Barcodes.

| Name | What it shows |
|---|---|
| [`table`](examples/TableExample.cs) | Tables: column widths, spans, styles, repeated headers |
| [`lists`](examples/ListsExample.cs) | Ordered, unordered and nested lists with eight marker types |
| [`charts`](examples/ChartingExample.cs) | Bar, line and pie charts |
| [`barcodes`](examples/BarcodeGeneration.cs) | 1D and 2D barcodes |
| [`call-log`](examples/CallLogReport.cs) | A 20-page landscape call log table |

### Graphics, images and colour

In the documentation: Drawing Shapes, XGraphics, Images, Colors, Transparency.

| Name | What it shows |
|---|---|
| [`shapes`](examples/DrawingShapes.cs) | Lines, rectangles, circles, ellipses and polygons |
| [`xgraphics`](examples/XGraphicsExample.cs) | The XGraphics drawing surface: pens, brushes, paths, transforms |
| [`images`](examples/ImageEmbed.cs) | PNG and SVG images |
| [`colors`](examples/ColorsAndStyles.cs) | RGB and CMYK text, line and fill colours |
| [`gradients`](examples/ColorGradients.cs) | Linear and radial gradients |
| [`spot-colors`](examples/SpotColorsExample.cs) | Named spot colours with CMYK fallbacks |
| [`transparency`](examples/Transparency.cs) | Transparency and blend modes |
| [`clipping`](examples/ClippingPaths.cs) | Rectangular and circular clipping |
| [`transformations`](examples/GraphicTransformations.cs) | Rotated and scaled drawing: a diagonal watermark |
| [`certificate`](examples/CertificateExample.cs) | A certificate: gradient frame, guilloche rosettes, a seal with text on a circle |
| [`generative-art`](examples/GenerativeArtExample.cs) | Three full-page pieces of seeded generative art |
| [`calendar-2027`](examples/Calendar2027Example.cs) | A 2027 wall calendar with South African public holidays |

### Navigation, layers and attachments

In the documentation: Bookmarks and Links, Table of Contents, PDF Layers, File Attachments.

| Name | What it shows |
|---|---|
| [`bookmarks-links`](examples/BookmarksAndLinks.cs) | Bookmarks, and links to a web page and to another page |
| [`table-of-contents`](examples/TableOfContents.cs) | A table of contents with dot leaders and links |
| [`layers`](examples/PdfLayers.cs) | Layers a reader can switch on and off |
| [`layer-visibility`](examples/LayerVisibilityExample.cs) | Layers shown only when printed, or only on screen |
| [`attachments`](examples/FileAttachmentsExample.cs) | Files attached to the PDF: CSV, JSON and text |
| [`stamps`](examples/StampAndAttachExample.cs) | Stamp annotations and an attached file |

### Forms

In the documentation: Interactive Form Fields, AcroForm Styling, HTML Form to AcroForm Conversion.

| Name | What it shows |
|---|---|
| [`forms`](examples/InteractiveForms.cs) | Fillable form fields |
| [`styled-forms`](examples/StyledFormsExample.cs) | Every field type, styled, with actions and submit and reset buttons |
| [`html-form-fields`](examples/HtmlFormConversionExample.cs) | Inline-HTML form controls turned into PDF form fields |
| [`html-fillable-form`](examples/HtmlFillableForm.cs) | An HTML form printed by Chromium, with its controls made fillable *(Chromium)* |
| [`html-invoice`](examples/HtmlCalculatedInvoice.cs) | An HTML form turned into a fillable PDF invoice that adds itself up *(Chromium)* |
| [`file-upload-buttons`](examples/FileUploadButtons.cs) | HTML file inputs turned into buttons that open an upload page *(Chromium)* |

### HTML

In the documentation: Inline HTML, HTML-to-PDF Conversion.

| Name | What it shows |
|---|---|
| [`html-inline`](examples/InlineHtml.cs) | HTML drawn onto a page, without a browser |
| [`html-worker`](examples/HtmlWorkerExample.cs) | The lightweight HTML worker |
| [`html-to-pdf`](examples/HtmlToPdf.cs) | Full HTML and CSS to PDF through headless Chromium *(Chromium)* |
| [`html-page-sizes`](examples/HtmlMixedPageSizes.cs) | One HTML document with pages of different sizes and orientations *(Chromium)* |

### Markdown

In the documentation: Markdown to PDF, Markdown Pipeline, Mermaid Charts.

| Name | What it shows |
|---|---|
| [`markdown`](examples/MarkdownToPdfExample.cs) | Markdown to PDF, ending with a Mermaid diagram through headless Chromium *(Chromium)* |
| [`markdown-features`](examples/MarkdownFeaturesExample.cs) | Every Markdown element, with a chart TrinePDF drew as the picture, in two house styles |
| [`markdown-notes`](examples/MarkdownNotesExample.cs) | Linked notes with [[wikilinks]] and #tags, opening with a clickable knowledge graph |
| [`markdown-mermaid`](examples/MarkdownMermaidExample.cs) | Mermaid diagrams in Markdown: every diagram type, themes and the hand-drawn look *(Chromium)* |
| [`markdown-diagrams`](examples/MarkdownDiagramsExample.cs) | PlantUML, Graphviz and more in Markdown, drawn by a Kroki server (needs network) |
| [`markdown-markmap`](examples/MarkdownMarkmapExample.cs) | Markdown through your own HTML template: callouts, a Markmap mind map, Graphviz *(Chromium)* |
| [`markdown-pipeline`](examples/MarkdownPipelineExample.cs) | The two stages: Markdown to HTML, then HTML to PDF, each usable alone *(Chromium)* |

### Composing one PDF from several sources

In the documentation: Composing documents.

| Name | What it shows |
|---|---|
| [`composed-statement`](examples/ComposedStatement.cs) | Sections with their own page size, numbering, headers and footers *(Chromium)* |
| [`composed-from-json`](examples/CompositionFromJson.cs) | The same kind of statement, described in a JSON file *(Chromium)* |
| [`composed-encrypted-signed`](examples/ComposedEncryptedSigned.cs) | An HTML letter, a fillable form and a PDF in one pack, then protected *(Chromium)* |
| [`composed-cropped-pages`](examples/ComposedCroppedPages.cs) | An HTML cover with an existing PDF whose pages are cropped *(Chromium)* |

### Read and extract

In the documentation: PDF Reader, Text Extraction, Page Rendering.

| Name | What it shows |
|---|---|
| [`pdf-reader`](examples/PdfReaderExample.cs) | Open a PDF: version, pages, encryption, text with positions and fonts |
| [`text-extraction`](examples/TextExtractionExample.cs) | Read text back out of a PDF, with positions |
| [`region-text`](examples/RegionTextExample.cs) | Read the text inside a chosen rectangle of a page |
| [`call-log-numbers`](examples/CallLogNumberExtraction.cs) | Every phone number read back out of the 20-page call log |
| [`page-to-image`](examples/PageToImageExample.cs) | Draw a page as a PNG or JPEG |

### Pages, split, merge and size

In the documentation: Page Manipulation, Split and Merge, PDF Optimization, Resource Sharing.

| Name | What it shows |
|---|---|
| [`page-manipulation`](examples/PageManipulation.cs) | Move, delete and copy pages |
| [`split-merge`](examples/SplitMergeExample.cs) | Split a PDF and merge PDFs |
| [`optimize`](examples/OptimizeExample.cs) | Make an existing PDF smaller: three profiles compared |
| [`resource-sharing`](examples/ResourceOptimizationExample.cs) | One image on many pages stored once, and the speed or size preference |
| [`grayscale`](examples/ColorSpaceConversionExample.cs) | Convert a colour PDF to greyscale |

### Standards, security and signatures

In the documentation: PDF/A Compliance, PDF/UA Accessibility, Encryption and Digital Signatures.

| Name | What it shows |
|---|---|
| [`pdf-formats`](examples/PdfFormatsExample.cs) | One document saved as PDF, PDF/A-1b, PDF/A-2b and PDF/A-3b |
| [`pdfa`](examples/PdfACompliance.cs) | PDF/A output |
| [`pdfua`](examples/PdfUaExample.cs) | Tagged, accessible PDF (PDF/UA) |
| [`encrypted`](examples/EncryptedPdf.cs) | Passwords and permissions |
| [`signature`](examples/DigitalSignatureExample.cs) | A digital signature (experimental: check the result in your recipients' viewers) |

### Network access and fonts

- `markdown`, `markdown-mermaid` and `markdown-markmap` load their diagram scripts from a CDN (jsDelivr).
- `markdown-diagrams` sends each diagram's source to a [Kroki](https://kroki.io) server, which returns the picture.
  The public server is the default; the source travels in the URL, so for private documents run Kroki yourself
  (it ships as a Docker image) and set `KROKI_URL`, for example `KROKI_URL=http://localhost:8000`. Without a
  connection each diagram shows as a placeholder and the example prints a warning for each.
- `custom-font` uses a font installed on this machine (Roboto, DejaVu Sans, Liberation Sans, Arial or Segoe UI), or
  one in the folder named by `TRINEPDF_SAMPLE_FONT_DIR`.
- `custom-font`, `multilingual`, `cjk`, `rtl` and `system-fonts` use the fonts installed on this machine. A bare Linux
  container has none, so they say what they skipped. Install some first, for example
  `apt-get install fonts-dejavu fonts-noto-core fonts-noto-cjk`.

## The command-line tool

```bash
dotnet tool install --global TrinePDF.Cli
trinepdf --help
```

```bash
trinepdf merge cover.pdf report.pdf -o complete.pdf
trinepdf text report.pdf --pages 1-3
trinepdf tables timetable.pdf --output-dir tables
trinepdf convert notes.md -o notes.pdf
trinepdf inspect report.pdf --json
```

The [command-line walkthrough](cli) runs the main commands one after another on files it makes itself. Every command,
its options, the exit codes and the JSON output are in the *Command-line tool* guide in the documentation.

## Your licence key

Without a key every feature works, and the output carries an "unlicensed" notice: enough to try TrinePDF.
[Register at LicenseHub](https://licensehub.smithsoft.co.za/register) for your key and the full documentation, then
give the key to TrinePDF in one of two ways:

- set the `TRINEPDF_LICENSE_KEY` environment variable, or
- call `TrinePdfLicense.SetKey(...)` when your program starts, reading the key from your configuration.

The command-line tool reads the same variable, or a file named with `--license-file`. Keys are checked offline.
Never put a key in source control, and never paste one into an issue.

## Questions, bug reports and ideas

| You have | Go to |
|---|---|
| A bug: TrinePDF does something wrong | [A bug report](../../issues/new?template=bug_report.yml) |
| A question: how do I do something | [A question](../../issues/new?template=question.yml), or [Discussions](../../discussions) |
| A feature you need | [A feature request](../../issues/new?template=feature_request.yml) |
| An idea, or something you built with TrinePDF | [Discussions](../../discussions) |
| A question about your licence, key, trial or invoice | [LicenseHub](https://licensehub.smithsoft.co.za/): sign in, then Support |
| A security problem | [Report it privately](../../security/advisories/new). Not a public issue. |

[SUPPORT.md](SUPPORT.md) says what to include and what happens next. Please don't put licence keys, customer
documents or personal data in an issue or a discussion.

## Licence

TrinePDF is licensed software, not open source: see the
[TrinePDF licence](https://trinepdf.smithsoft.co.za/license/). The samples in this repository are provided for use
with TrinePDF under the same licence.

TrinePDF is a trademark of SmithSoft (Pty) Ltd.
