# TrinePDF: samples and issues

**TrinePDF** is a PDF library for .NET from SmithSoft. It writes PDF files in managed C# code: text, tables, images,
barcodes, charts, forms, HTML and Markdown to PDF, encryption, digital signatures, PDF/A and more.

This repository is the public place for **samples**, **questions** and **bug reports**. The library's source is
maintained privately.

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

## Getting TrinePDF

1. [Register at LicenseHub](https://licensehub.smithsoft.co.za/register). Registration gives you your licence key and
   the full documentation.
2. Add the package to your project. The first version on NuGet is on its way; this page will carry the install
   command when it is published.

## Samples

Runnable samples are added here with the first NuGet release: see [samples](samples).

## Questions and bug reports

Use this repository's [issues](../../issues). Please choose the form that fits:

- **Bug report:** something TrinePDF does wrong. A small piece of code that shows it, and the PDF if you can share
  it, get the fastest answer.
- **Question:** how to do something.
- **Feature request:** something you need that TrinePDF doesn't do yet.

Please don't put licence keys, customer documents or personal data in an issue. For anything private, including
security reports and questions about your licence, use the support address on the
[website](https://trinepdf.smithsoft.co.za/).

## Licence

TrinePDF is licensed software: see the [TrinePDF licence](https://trinepdf.smithsoft.co.za/license/). The samples in
this repository are provided for use with TrinePDF under the same licence.

TrinePDF is a trademark of SmithSoft (Pty) Ltd.
