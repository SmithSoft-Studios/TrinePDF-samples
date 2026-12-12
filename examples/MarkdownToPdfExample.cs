// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Markdown;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates converting a realistic README-style Markdown string to PDF using
/// <see cref="MarkdownToPdf"/>. Runs the same input through both default options
/// and a customized <see cref="MarkdownConversionOptions"/> pipeline, then prints
/// the conversion metrics reported by <see cref="MarkdownConversionResult"/>.
/// </summary>
public static class MarkdownToPdfExample
{
    public static void Run()
    {
        Console.WriteLine("=== Markdown-to-PDF Example ===");

        // A realistic README-style markdown payload exercising every major CommonMark
        // + GFM construct that TrinePDF.Markdown supports.
        const string markdown = """
            # TrinePDF Markdown Demo

            Welcome to the **TrinePDF** Markdown-to-PDF renderer. This document is a
            short, self-contained showcase that converts *inline styling*, lists,
            code, tables, and more into a polished PDF.

            ## Features

            TrinePDF.Markdown supports the constructs you expect from a modern
            README file:

            - Headings (levels 1 through 6)
            - **Bold**, *italic*, and ~~strikethrough~~ runs
            - Inline `code` spans and fenced code blocks
            - Ordered and unordered lists, including task lists
            - Tables, blockquotes, hyperlinks, and horizontal rules

            ### Installation

            Add the package reference and you are ready to go:

            1. Install the NuGet package `TrinePDF.Markdown`.
            2. Add `using TrinePDF.Markdown;` to your source file.
            3. Call `MarkdownToPdf.ConvertToBytes(markdown)` or one of its overloads.

            ### Quick Start

            ```csharp
            using TrinePDF.Markdown;

            var markdown = File.ReadAllText("README.md");
            var result   = MarkdownToPdf.ConvertToBytes(markdown);
            File.WriteAllBytes("README.pdf", result.OutputBytes!);
            ```

            ## Supported Syntax

            | Feature        | Inline Example            | Notes                       |
            | -------------- | ------------------------- | --------------------------- |
            | Bold           | `**bold**`                | Rendered with bold weight   |
            | Italic         | `*italic*`                | Rendered with italic weight |
            | Strikethrough  | `~~struck~~`              | GFM extension               |
            | Inline code    | `` `code` ``              | Monospace + tinted fill     |
            | Hyperlink      | `[text](https://...)`     | Coloured and clickable      |

            > **Tip:** Blockquotes inherit the surrounding document styling and can
            > contain *any* inline markup, including [links](https://example.com).

            ### Roadmap

            - [x] CommonMark core (headings, emphasis, lists, code, links)
            - [x] GFM extensions (tables, task lists, strikethrough)
            - [ ] Footnotes and definition lists
            - [ ] Custom theming via CSS tokens

            ---

            For more information, visit the project page at
            [trinepdf.smithsoft.co.za](https://trinepdf.smithsoft.co.za/).
            """;

        // ── 1. Default options conversion ─────────────────────────────────
        var defaultResult = MarkdownToPdf.ConvertToBytes(markdown);

        var defaultPath = Path.Combine(AppContext.BaseDirectory, "markdown_default.pdf");
        File.WriteAllBytes(defaultPath, defaultResult.OutputBytes!);

        Console.WriteLine();
        Console.WriteLine("  [Default options]");
        Console.WriteLine($"    Output:              {defaultPath}");
        Console.WriteLine($"    PageCount:           {defaultResult.PageCount}");
        Console.WriteLine($"    WordCount:           {defaultResult.WordCount}");
        Console.WriteLine($"    ImagesEmbedded:      {defaultResult.ImagesEmbedded}");
        Console.WriteLine($"    ImagesSkipped:       {defaultResult.ImagesSkipped}");
        Console.WriteLine($"    Warnings:            {defaultResult.Warnings.Count}");
        Console.WriteLine($"    ElapsedMilliseconds: {defaultResult.ElapsedMilliseconds}");

        // ── 2. Custom options conversion ──────────────────────────────────
        var customOptions = MarkdownConversionOptions.Default
            .WithPageSize(PageSize.Letter)
            .WithMargins(25, 25, 25, 25)
            .WithMetadata("Demo", "TrinePDF");

        var customResult = MarkdownToPdf.ConvertToBytes(markdown, customOptions);

        var customPath = Path.Combine(AppContext.BaseDirectory, "markdown_custom.pdf");
        File.WriteAllBytes(customPath, customResult.OutputBytes!);

        Console.WriteLine();
        Console.WriteLine("  [Custom options: Letter, 25mm margins, metadata]");
        Console.WriteLine($"    Output:              {customPath}");
        Console.WriteLine($"    PageCount:           {customResult.PageCount}");
        Console.WriteLine($"    WordCount:           {customResult.WordCount}");
        Console.WriteLine($"    ImagesEmbedded:      {customResult.ImagesEmbedded}");
        Console.WriteLine($"    ImagesSkipped:       {customResult.ImagesSkipped}");
        Console.WriteLine($"    Warnings:            {customResult.Warnings.Count}");
        Console.WriteLine($"    ElapsedMilliseconds: {customResult.ElapsedMilliseconds}");

        // ── 3. Comparison summary ────────────────────────────────────────
        var defaultBytes = new FileInfo(defaultPath).Length;
        var customBytes = new FileInfo(customPath).Length;
        var pageDelta = customResult.PageCount - defaultResult.PageCount;
        var byteDelta = customBytes - defaultBytes;

        Console.WriteLine();
        Console.WriteLine("  [Summary]");
        Console.WriteLine($"    Default: {defaultResult.PageCount} page(s), {defaultBytes:N0} bytes, {defaultResult.ElapsedMilliseconds} ms");
        Console.WriteLine($"    Custom:  {customResult.PageCount} page(s), {customBytes:N0} bytes, {customResult.ElapsedMilliseconds} ms");
        Console.WriteLine($"    Delta:   {pageDelta:+#;-#;0} page(s), {byteDelta:+#,0;-#,0;0} bytes");

        // Reuse a single browser for a sequential batch; diagrams remain explicitly opt-in.
        var fullOptions = MarkdownConversionOptions.Default
            .WithFullFidelity(true).WithMermaidRendering(true);
        using var session = new MarkdownConversionSession(fullOptions);
        var mixedMarkdown = markdown + """


            ## Conversion Pipeline

            ```mermaid
            flowchart LR
                A[Markdown source] --> B[Styled HTML] --> C[PDF document]
            ```
            """;
        for (var index = 1; index <= 2; index++)
        {
            var path = Path.Combine(AppContext.BaseDirectory, $"markdown_full_batch_{index}.pdf");
            var result = session.Convert(mixedMarkdown, path);
            Console.WriteLine($"    Batch {index}: {path}, {result.PageCount} pages, {result.ElapsedMilliseconds} ms");
            foreach (var warning in result.Warnings)
                Console.WriteLine($"    Warning: {warning}");
        }
    }
}
