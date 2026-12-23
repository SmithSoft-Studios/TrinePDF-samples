// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Markdown;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates the separable Markdown conversion pipeline exposed by TrinePDF.Markdown:
/// <list type="number">
///   <item><description><see cref="MarkdownConverter.ToHtml(string)"/> — Markdown to HTML only.</description></item>
///   <item><description><c>TrinePDF.Html.HtmlToPdfConverter.Convert</c> — HTML to PDF via PuppeteerSharp.</description></item>
///   <item><description><see cref="MarkdownToPdf.Convert(string, string)"/> — one-sweep Markdown to PDF that chains the two stages.</description></item>
/// </list>
/// </summary>
/// <remarks>
/// <para>
/// The sample Markdown is deliberately rich — headings, lists, tables, code,
/// blockquotes, task lists, and four Mermaid diagram types — so the generated
/// <c>markdown_pipeline_fullfidelity.pdf</c> exercises the full rendering stack
/// (Markdig → HTML → PuppeteerSharp → Mermaid.js) end-to-end.
/// </para>
/// </remarks>
public static class MarkdownPipelineExample
{
    public static void Run()
    {
        Console.WriteLine("=== Markdown Pipeline Example ===");

        const string markdown = """
            # TrinePDF Pipeline Showcase

            > A comprehensive Markdown → HTML → PDF demo. Every CommonMark + GFM
            > feature below renders in the full-fidelity PDF — including the
            > Mermaid diagrams below which are executed by the headless browser
            > during export.

            ## Why a pipeline?

            The **TrinePDF Markdown** library exposes three composable entry points:

            1. **Stage 1** — `MarkdownConverter.ToHtml(markdown)` turns Markdown into
               HTML via [Markdig](https://github.com/xoofx/markdig). No browser needed.
            2. **Stage 2** — `HtmlToPdfConverter.Convert(html, path)` renders HTML to
               PDF via a headless Chromium process (PuppeteerSharp).
            3. **One-sweep** — `MarkdownToPdf.Convert(markdown, path, options)` chains
               both stages. Use `WithFullFidelity(true)` to route through Stage 2.

            | Stage     | Input    | Output | Dependencies          |
            |-----------|----------|--------|-----------------------|
            | ToHtml    | Markdown | HTML   | Markdig only          |
            | HtmlToPdf | HTML     | PDF    | PuppeteerSharp        |
            | Convert   | Markdown | PDF    | Markdig + PuppeteerSharp |

            ## Inline formatting

            The renderer handles **bold**, *italic*, ~~strikethrough~~, `inline code`,
            [hyperlinks](https://example.com), and any combination thereof.
            Mathematical-looking expressions like `E = mc^2` are rendered as code.

            ## Lists

            ### Ordered list

            1. First item
            2. Second item with a **bold** run
            3. Third item

            ### Unordered list

            - CommonMark spec compliance
            - GFM tables and task lists
            - Zero native dependencies in the lightweight path

            ### Task list

            - [x] Lightweight renderer (AngleSharp)
            - [x] Full-fidelity renderer (PuppeteerSharp)
            - [x] Mermaid diagram support
            - [ ] Syntax highlighting for code blocks

            ## Code block

            ```csharp
            using TrinePDF.Markdown;

            var options = MarkdownConversionOptions.Default
                .WithFullFidelity(true)
                .WithMermaidRendering(true);

            var result = MarkdownToPdf.ConvertFile("README.md", "README.pdf", options);
            Console.WriteLine($"Generated {result.PageCount} pages.");
            ```

            ---

            ## Mermaid diagrams

            Four diagram types below. In the full-fidelity PDF these render as
            actual SVG diagrams; in the lightweight PDF they fall back to code blocks.

            ### Flowchart

            ```mermaid
            flowchart LR
                MD[Markdown source]
                H[HTML]
                PDF[PDF]
                MD -->|Markdig| H
                H -->|Chromium| PDF
                H -.-> Inline[Inline CSS renderer]
                Inline -.->|Lightweight| PDF
            ```

            ### Sequence diagram

            ```mermaid
            sequenceDiagram
                autonumber
                participant User
                participant Markdig
                participant Chromium
                participant Mermaid as mermaid.js
                User->>Markdig: Markdown text
                Markdig-->>User: HTML (with mermaid divs)
                User->>Chromium: Load HTML
                Chromium->>Mermaid: Fetch + run()
                Mermaid-->>Chromium: SVG diagrams
                Chromium-->>User: Printed PDF
            ```

            ### Class diagram

            ```mermaid
            classDiagram
                class MarkdownToPdf {
                    +Convert(md, path) ConversionResult
                    +ConvertFile(mdPath, path) ConversionResult
                    +ConvertToBytes(md) ConversionResult
                }
                class MarkdownConverter {
                    +ToHtml(md) string
                    +FileToHtml(path) string
                }
                class MarkdownConversionOptions {
                    +WithFullFidelity(bool) Options
                    +WithMermaidRendering(bool) Options
                    +WithMermaidTheme(theme) Options
                }
                MarkdownToPdf --> MarkdownConverter : delegates Stage 1
                MarkdownToPdf --> MarkdownConversionOptions : uses
            ```

            ### Gantt chart

            ```mermaid
            gantt
                title TrinePDF Release Plan
                dateFormat  YYYY-MM-DD
                section Core
                Markdown pipeline       :done,    p1, 2026-02-01, 20d
                Mermaid support         :done,    p2, after p1, 14d
                Inline render overlap   :active,  p3, after p2, 3d
                section Docs
                Wiki update             :         d1, after p3, 5d
                Examples refresh        :         d2, after p3, 3d
            ```

            ---

            ## Takeaway

            > **Tip** — for most documentation workflows the lightweight path is
            > fast enough and renders everything except Mermaid. Only enable
            > `WithFullFidelity(true)` when you need diagrams or advanced CSS.

            See `MermaidChartsExample.cs` for a Mermaid-only deep dive, and
            `MarkdownToPdfExample.cs` for a lighter introduction.
            """;

        // ── Stage 1: Markdown -> HTML ────────────────────────────────────
        var html = MarkdownConverter.ToHtml(markdown);
        var firstChars = html.Length <= 200 ? html : html.AsSpan(0, 200).ToString();

        Console.WriteLine();
        Console.WriteLine("  [Stage 1: MarkdownConverter.ToHtml]");
        Console.WriteLine($"    HtmlLength: {html.Length:N0} chars");
        Console.WriteLine("    First 200 chars:");
        Console.WriteLine("    " + firstChars.Replace("\n", "\n    "));
        Console.WriteLine();

        // ── Stage 2: HTML -> PDF (shown as commented sample code) ────────
        Console.WriteLine("  [Stage 2: HtmlToPdfConverter.Convert]");
        Console.WriteLine("    (see inline comments in source for sample code)");
        Console.WriteLine();

        // ── One-sweep (lightweight, no Puppeteer) ────────────────────────
        var lightweightPath = Path.Combine(AppContext.BaseDirectory, "markdown_pipeline_lightweight.pdf");
        var lightweightResult = MarkdownToPdf.Convert(markdown, lightweightPath);

        Console.WriteLine("  [One-sweep: MarkdownToPdf.Convert (lightweight / default)]");
        Console.WriteLine($"    Output:              {lightweightResult.OutputPath ?? lightweightPath}");
        Console.WriteLine($"    PageCount:           {lightweightResult.PageCount}");
        Console.WriteLine($"    WordCount:           {lightweightResult.WordCount}");
        Console.WriteLine($"    ElapsedMilliseconds: {lightweightResult.ElapsedMilliseconds}");
        Console.WriteLine();

        // ── One-sweep full-fidelity (Mermaid diagrams render visually) ──
        var fullFidelityPath = Path.Combine(AppContext.BaseDirectory, "markdown_pipeline_fullfidelity.pdf");
        var fullFidelityOptions = MarkdownConversionOptions.Default
            .WithFullFidelity(true)
            .WithMermaidRendering(true);

        Console.WriteLine("  [One-sweep: MarkdownToPdf.Convert (full-fidelity + Mermaid)]");
        try
        {
            var ffResult = MarkdownToPdf.Convert(markdown, fullFidelityPath, fullFidelityOptions);
            Console.WriteLine($"    Output:              {ffResult.OutputPath ?? fullFidelityPath}");
            Console.WriteLine($"    PageCount:           {ffResult.PageCount}");
            Console.WriteLine($"    WordCount:           {ffResult.WordCount}");
            Console.WriteLine($"    ElapsedMilliseconds: {ffResult.ElapsedMilliseconds}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("    Skipped: full-fidelity conversion unavailable in this environment.");
            Console.WriteLine($"    Reason:  {ex.GetType().Name} -- {ex.Message}");
        }
    }
}
