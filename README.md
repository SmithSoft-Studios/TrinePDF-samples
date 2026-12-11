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
| `encrypted` | [EncryptedPdf.cs](examples/EncryptedPdf.cs) | Passwords and permissions |
| `forms` | [InteractiveForms.cs](examples/InteractiveForms.cs) | Fillable form fields |
| `split-merge` | [SplitMergeExample.cs](examples/SplitMergeExample.cs) | Split a PDF and merge PDFs |
| `text-extraction` | [TextExtractionExample.cs](examples/TextExtractionExample.cs) | Read text back out of a PDF |
| `pdfa` | [PdfACompliance.cs](examples/PdfACompliance.cs) | PDF/A output |

Examples that save a PDF write it next to the built program and print the path.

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
