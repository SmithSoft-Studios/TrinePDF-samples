// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Charting;
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Markdown;
using TrinePDF.Reader;

namespace TrinePDF.Examples;

/// <summary>
/// A tour of every Markdown element TrinePDF.Markdown draws without a browser: headings, emphasis, code,
/// lists, task lists, quotes, tables, definition lists, footnotes, abbreviations, inline HTML and an image.
/// The image is a chart that TrinePDF draws first and saves as a PNG, so the Markdown file can embed it.
/// The same file is converted twice, in two house styles.
/// </summary>
public static class MarkdownFeaturesExample
{
    public static void Run()
    {
        Console.WriteLine("=== Markdown Feature Tour ===");

        // The Markdown file and its picture sit side by side, as they would in a docs folder.
        string folder = Path.Combine(AppContext.BaseDirectory, "markdown_features");
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, "reading-times.png"), DrawChartAsPng());
        string source = Path.Combine(folder, "field-guide.md");
        File.WriteAllText(source, FieldGuide);

        // 1. The defaults: A4, Helvetica 11 pt, 20 mm margins. ConvertFile resolves "reading-times.png"
        //    against the Markdown file's own folder.
        Report("Default style", MarkdownToPdf.ConvertFile(source,
            Path.Combine(AppContext.BaseDirectory, "markdown_features.pdf")));

        // 2. A second house style: US Letter, Times body text, wider margins and document metadata.
        var bookish = MarkdownConversionOptions.Default
            .WithPageSize(PageSize.Letter)
            .WithMargins(top: 25, bottom: 25, left: 30, right: 30)
            .WithBodyFont("Times-Roman", 11.5)
            .WithCodeFont("Courier")
            .WithMetadata(title: "A Field Guide to Markdown", author: "TrinePDF samples");
        Report("Letter, Times, wide margins", MarkdownToPdf.ConvertFile(source,
            Path.Combine(AppContext.BaseDirectory, "markdown_features_letter.pdf"), bookish));
    }

    private static void Report(string label, MarkdownConversionResult result)
    {
        Console.WriteLine($"  [{label}]");
        Console.WriteLine($"    Output:   {result.OutputPath}");
        Console.WriteLine($"    Pages:    {result.PageCount}, words: {result.WordCount}, images: {result.ImagesEmbedded} embedded, "
            + $"{result.ImagesSkipped} skipped, {result.ElapsedMilliseconds} ms");
        foreach (string warning in result.Warnings)
            Console.WriteLine($"    Warning:  {warning}");
    }

    /// <summary>Draws a column chart on a small page and renders that page as a PNG.</summary>
    private static byte[] DrawChartAsPng()
    {
        // SetCustomPageSize takes portrait dimensions and a landscape document swaps them, so a wide
        // page is made in a portrait document.
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetCustomPageSize(150, 90);
        doc.AddPage();
        var chart = new ChartBuilder()
            .SetType(ChartType.Column)
            .SetTitle("Minutes to read, by section")
            .AddSeries("Minutes", [
                new DataPoint(1, 2, "Text"),
                new DataPoint(2, 3, "Lists"),
                new DataPoint(3, 4, "Code"),
                new DataPoint(4, 5, "Tables"),
                new DataPoint(5, 2, "Extras"),
            ])
            .SetColors([PdfColor.RGB(37, 99, 175)])
            .SetYAxis(y => { y.Min = 0; y.Title = "Minutes"; })
            .Build();
        doc.RenderChart(chart, 5, 4, 140, 72);
        return PdfReader.Open(doc.ToByteArray()).RenderPage(0, dpi: 150);
    }

    private const string FieldGuide = """
        # A Field Guide to Markdown

        Markdown is a way of writing formatted text with plain punctuation. This guide shows each
        element TrinePDF draws, with the Markdown that makes it, so you can see both at once. It was
        written as a `.md` file and converted with one call to `MarkdownToPdf.ConvertFile`.

        ## Text and emphasis

        Wrap words in one asterisk for *italic*, two for **bold** and three for ***both***. Emphasis
        nests, so you can write **bold text with an *italic* word inside**. Two tildes ~~strike a
        mistake through~~, and backticks mark `inline code`.

        A few extras come from the Markdig parser: H~2~O uses a subscript, E = mc^2^ a superscript,
        and ==marked text== is highlighted.

        You can also drop into HTML for the odd effect: <span style="color:#b45309">amber text</span>,
        <u>underlined words</u>, a keyboard shortcut such as <kbd>Ctrl</kbd>+<kbd>S</kbd>, and
        <small>small print</small>.

        The HTML and PDF abbreviations in this paragraph carry definitions, written below the text.

        *[HTML]: HyperText Markup Language
        *[PDF]: Portable Document Format

        ### Third-level heading

        Headings run from one to six hash marks.

        #### Fourth-level heading

        ##### Fifth-level heading

        ###### Sixth-level heading

        ## Lists

        Unordered lists use dashes or asterisks, and indent to nest:

        - Planning
          - Write the outline
          - Gather the pictures
        - Writing
          - First draft
            - Read it aloud
        - Publishing

        Ordered lists keep the number you start from. This one starts at 4:

        4. Convert the file
        5. Check the warnings
        6. Send the PDF

        Task lists show what is done:

        - [x] Headings and paragraphs
        - [x] Tables and lists
        - [ ] Diagrams (see the Mermaid sample)

        ## Quotes

        > Write the way you talk, then tidy it up.
        >
        > > A quote can hold another quote, *with emphasis* and `code` inside.

        ## Code

        A fenced block keeps its spacing exactly:

        ```csharp
        using TrinePDF.Markdown;

        var result = MarkdownToPdf.ConvertFile("field-guide.md", "field-guide.pdf");
        Console.WriteLine($"{result.PageCount} pages");
        ```

        Indenting by four spaces makes a code block too:

            dotnet add package TrinePDF.Markdown

        ---

        ## Tables

        A colon in the divider row sets each column's alignment.

        | Element        | You type             | Alignment |   Minutes |
        | :------------- | :------------------: | :-------: | --------: |
        | Bold           | `**bold**`           |   left    |       0.5 |
        | Table          | pipes and dashes     |  centre   |       3.0 |
        | Footnote       | `[^1]`               |   right   |      1.25 |

        ## Pictures

        The chart below was drawn by TrinePDF, saved as a PNG next to this file, then embedded with
        `![...](reading-times.png)`.

        ![Minutes to read each section](reading-times.png)

        ## Definitions

        Lightweight mode
        : Draws the PDF directly, with no browser. Fast, and the default.

        Full fidelity
        : Prints through headless Chromium, for browser CSS and Mermaid diagrams.

        ## Links and footnotes

        Write a link as [text in brackets](https://trinepdf.smithsoft.co.za/), or put a web address in
        angle brackets: <https://www.commonmark.org/>. Footnotes are numbered for you[^spec] and
        collected at the end of the document[^end].

        [^spec]: CommonMark is the standard most Markdown tools follow.
        [^end]: Like this one.
        """;
}
