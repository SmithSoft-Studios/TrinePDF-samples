# TrinePDF: samples and issues

**TrinePDF** is a PDF library for .NET 10 and later, from SmithSoft. It creates, reads, renders, splits and merges
PDF documents in managed C#: text, tables, images, barcodes, charts, forms, HTML and Markdown to PDF, encryption,
PDF/A and more.

This repository is the public place for **runnable samples**, **questions** and **bug reports**. The library's source
is maintained privately.

**Website:** [trinepdf.smithsoft.co.za](https://trinepdf.smithsoft.co.za/) ·
**Key and full documentation:** [register at LicenseHub](https://licensehub.smithsoft.co.za/register) ·
**Licence:** [trinepdf.smithsoft.co.za/license](https://trinepdf.smithsoft.co.za/license/)

## A first PDF

```csharp
using TrinePDF.Core;

using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
doc.AddPage();
doc.SetFont("Helvetica", FontStyle.None, 16);
doc.Cell(0, 10, "Hello, World!", newLine: true, align: TextAlign.Center);
doc.Save("hello_world.pdf");
```

## Run the samples

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). Clone this repository, then from its root:

```bash
dotnet run --project quickstarts/Quickstart.Core
```

```bash
dotnet run --project examples -- all
```

The projects take TrinePDF from NuGet (the newest 1.x; the version is set once, in `Directory.Build.props`).

### Quickstarts

One small console project per package. Each writes a PDF to the current folder, checks its own output and prints
`OK`.

| Project | Package | What it does |
|---|---|---|
| [Quickstart.Core](quickstarts/Quickstart.Core/Program.cs) | `TrinePDF` | Text, a table and an image; reads the text back |
| [Quickstart.HtmlInline](quickstarts/Quickstart.HtmlInline/Program.cs) | `TrinePDF.Html.Inline` | A short piece of HTML drawn onto a page, without a browser |
| [Quickstart.Markdown](quickstarts/Quickstart.Markdown/Program.cs) | `TrinePDF.Markdown` | A Markdown heading and table to PDF |

### Examples

One project, one file per subject. Run `dotnet run --project examples` for the list, or name one:

```bash
dotnet run --project examples -- table
```

| Name | File | What it shows |
|---|---|---|
| `hello-world` | [HelloWorld.cs](examples/HelloWorld.cs) | One page, one line of text |
| `table` | [TableExample.cs](examples/TableExample.cs) | Tables: column widths, spans, styles, repeated headers |
| `headers-footers` | [HeadersAndFooters.cs](examples/HeadersAndFooters.cs) | A header and a footer on every page, with page numbers |
| `barcodes` | [BarcodeGeneration.cs](examples/BarcodeGeneration.cs) | 1D and 2D barcodes |
| `charts` | [ChartingExample.cs](examples/ChartingExample.cs) | Bar, line and pie charts |
| `forms` | [InteractiveForms.cs](examples/InteractiveForms.cs) | Fillable form fields |
| `html-inline` | [InlineHtml.cs](examples/InlineHtml.cs) | HTML drawn onto a page, without a browser |
| `markdown` | [MarkdownToPdfExample.cs](examples/MarkdownToPdfExample.cs) | Markdown to PDF |
| `markdown-features` | [MarkdownFeaturesExample.cs](examples/MarkdownFeaturesExample.cs) | Every Markdown element (headings, emphasis, lists, task lists, quotes, code, tables, definitions, footnotes, abbreviations, inline HTML) with a chart TrinePDF drew as the picture, in two house styles |
| `markdown-notes` | [MarkdownNotesExample.cs](examples/MarkdownNotesExample.cs) | Linked notes with `[[wikilinks]]` and `#tags` in one PDF that opens with a clickable knowledge graph, with bookmarks and backlinks |
| `markdown-mermaid` | [MarkdownMermaidExample.cs](examples/MarkdownMermaidExample.cs) | Mermaid diagrams written in Markdown: one of each type (flowchart, sequence, class, state, ER, Gantt, pie, journey, git graph, mind map, timeline, quadrant, XY, Sankey, block, C4), then each theme and the hand-drawn look |
| `markdown-diagrams` | [MarkdownDiagramsExample.cs](examples/MarkdownDiagramsExample.cs) | PlantUML, C4-PlantUML, Graphviz, ditaa, erd and Vega-Lite code blocks in Markdown, drawn as images by a Kroki server, without a browser |
| `markdown-markmap` | [MarkdownMarkmapExample.cs](examples/MarkdownMarkmapExample.cs) | Markdown printed through your own HTML template: house styling, boxed note, tip and warning callouts, code highlighting, a Markmap mind map and Graphviz drawn in the browser |
| `html-to-pdf` | [HtmlToPdf.cs](examples/HtmlToPdf.cs) | Full HTML and CSS to PDF through headless Chromium |
| `html-invoice` | [HtmlCalculatedInvoice.cs](examples/HtmlCalculatedInvoice.cs) | An HTML form turned into a fillable PDF invoice that adds itself up |
| `text-extraction` | [TextExtractionExample.cs](examples/TextExtractionExample.cs) | Read text back out of a PDF, with positions |
| `region-text` | [RegionTextExample.cs](examples/RegionTextExample.cs) | Read the text inside a chosen rectangle of a page |
| `call-log` | [CallLogReport.cs](examples/CallLogReport.cs) | A 20-page landscape call log: a table of dates, numbers dialled, durations and extensions |
| `call-log-numbers` | [CallLogNumberExtraction.cs](examples/CallLogNumberExtraction.cs) | Every phone number read back out of that call log, from each column that holds them, on every page |
| `page-to-image` | [PageToImageExample.cs](examples/PageToImageExample.cs) | Draw a page as a PNG or JPEG |
| `split-merge` | [SplitMergeExample.cs](examples/SplitMergeExample.cs) | Split a PDF and merge PDFs |
| `optimize` | [OptimizeExample.cs](examples/OptimizeExample.cs) | Make an existing PDF smaller: three profiles compared |
| `pdf-formats` | [PdfFormatsExample.cs](examples/PdfFormatsExample.cs) | One document saved as PDF, PDF/A-1b, PDF/A-2b and PDF/A-3b |
| `pdfa` | [PdfACompliance.cs](examples/PdfACompliance.cs) | PDF/A output |
| `pdfua` | [PdfUaExample.cs](examples/PdfUaExample.cs) | Tagged, accessible PDF (PDF/UA) |
| `encrypted` | [EncryptedPdf.cs](examples/EncryptedPdf.cs) | Passwords and permissions |
| `signature` | [DigitalSignatureExample.cs](examples/DigitalSignatureExample.cs) | A digital signature (experimental) |
| `certificate` | [CertificateExample.cs](examples/CertificateExample.cs) | A certificate: gradient frame, guilloche rosettes, a seal with text set around a circle, a drawn signature |
| `generative-art` | [GenerativeArtExample.cs](examples/GenerativeArtExample.cs) | Three seeded pieces of generative art: spirograph curves, Truchet tiles, packed spheres |
| `font-specimen` | [FontSpecimenExample.cs](examples/FontSpecimenExample.cs) | A type specimen: the standard fonts, Symbol and ZapfDingbats, sizes, letter spacing, scaling, outline text, installed fonts |
| `multilingual` | [MultilingualExample.cs](examples/MultilingualExample.cs) | Hello, world in 33 languages and 25 scripts: right to left, CJK, and Indic and Southeast Asian scripts shaped left to right, with fonts found on this machine |
| `calendar-2027` | [Calendar2027Example.cs](examples/Calendar2027Example.cs) | A 2027 wall calendar with week numbers and South African public holidays |

`all` runs every example except `markdown`, `html-to-pdf`, `html-invoice`, `markdown-mermaid` and `markdown-markmap`: those use
headless Chromium, which is downloaded the first time. Name them to run them.

Some examples need network access:

- `markdown`, `markdown-mermaid` and `markdown-markmap` load their diagram scripts from a CDN (jsDelivr).
- `markdown-diagrams` sends each diagram's source to a [Kroki](https://kroki.io) server, which returns the picture.
  The public server is the default; the source travels in the URL, so for private documents run Kroki yourself
  (it ships as a Docker image) and set `KROKI_URL`, for example `KROKI_URL=http://localhost:8000`. Without a
  connection each diagram shows as a placeholder and the example prints a warning for each. A server on your own
  network is trusted by name and port with `WithTrustedImageHosts`; other private addresses stay refused.

`TrinePDF.Html` and `TrinePDF.Markdown` need the HTML and Markdown add-on for output without the unlicensed notice.

Examples that save files write them next to the built program and print the path.

## Your licence key

Without a key every feature works, and the output carries an "unlicensed" notice: enough to try TrinePDF.
[Register at LicenseHub](https://licensehub.smithsoft.co.za/register) for your key and the full documentation, then
give the key to TrinePDF in one of two ways:

- set the `TRINEPDF_LICENSE_KEY` environment variable, or
- call `TrinePdfLicense.SetKey(...)` when your program starts, reading the key from your configuration.

Keys are checked offline. Never put a key in source control, and never paste one into an issue.

## Using TrinePDF in your own project

```bash
dotnet add package TrinePDF
```

On Linux, also add the native parts that SkiaSharp and HarfBuzzSharp need:

```bash
dotnet add package SkiaSharp.NativeAssets.Linux.NoDependencies
```

```bash
dotnet add package HarfBuzzSharp.NativeAssets.Linux
```

## Questions and bug reports

Use this repository's [issues](../../issues) and choose the form that fits: a bug report, a question or a feature
request. [SUPPORT.md](SUPPORT.md) says what to include and what happens next.

Please don't put licence keys, customer documents or personal data in an issue. For a security problem, see
[SECURITY.md](SECURITY.md).

## Licence

TrinePDF is licensed software, not open source: see the
[TrinePDF licence](https://trinepdf.smithsoft.co.za/license/). The samples in this repository are provided for use
with TrinePDF under the same licence.

TrinePDF is a trademark of SmithSoft (Pty) Ltd.
