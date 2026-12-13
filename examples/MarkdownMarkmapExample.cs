// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Net;
using TrinePDF.Html;
using TrinePDF.Markdown;

namespace TrinePDF.Examples;

/// <summary>
/// The two-stage Markdown pipeline: MarkdownConverter.ToHtml turns Markdown into HTML, the sample puts it
/// in its own page template, and HtmlToPdfConverter prints the page with Chromium. The template adds what
/// the converter leaves to you: house styling, boxed :::note / :::tip / :::warning callouts, code
/// highlighting, a Markmap mind map drawn from a Markdown outline and a Graphviz diagram drawn in the browser.
/// Needs a browser (Chromium is downloaded on first run) and network access for the scripts from the CDN.
/// </summary>
public static class MarkdownMarkmapExample
{
    public static async Task RunAsync()
    {
        Console.WriteLine("=== Markdown Through Your Own HTML Template ===");

        // Stage 1: Markdown to body HTML. Raw <script> elements in Markdown are removed here, which is why
        // the scripts live in the template below and not in the document.
        string body = MarkdownConverter.ToHtml(Document);

        // The mind map and the graph are written in their own languages; the template carries their
        // source, HTML-encoded, in hidden <pre> elements that the page script reads.
        string html = Template
            .Replace("{{BODY}}", body)
            .Replace("{{OUTLINE}}", WebUtility.HtmlEncode(Outline))
            .Replace("{{DOT}}", WebUtility.HtmlEncode(Dot));

        // Stage 2: HTML to PDF. The page draws its diagrams after it loads, so the PDF is printed only when
        // the page sets window.__ready; a failure it records in window.__renderError fails the conversion.
        var options = new HtmlPdfOptions
        {
            MarginTop = 16,
            MarginBottom = 18,
            MarginLeft = 16,
            MarginRight = 16,
            Title = "Spokes City Bikes: e-bike trial report",
            Author = "Spokes City Bikes",
            WaitForFunction = "() => window.__ready === true || !!window.__renderError",
            WaitFailureExpression = "window.__renderError",
            WaitForFunctionTimeoutMs = 60_000,
            FailOnWaitTimeout = true,
            DisplayHeaderFooter = true,
            HeaderTemplate = "<div></div>",
            // Kept to the left: the evaluation notice of an unlicensed run sits at the bottom right.
            FooterTemplate = "<div style='font-size:8px; width:100%; padding:0 16mm; color:#667;'>"
                + "Spokes City Bikes: e-bike trial report &middot; page <span class='pageNumber'></span> of <span class='totalPages'></span></div>",
        };

        var path = Path.Combine(AppContext.BaseDirectory, "markdown_markmap.pdf");
        await using var converter = new HtmlToPdfConverter();
        await converter.ConvertToFileAsync(html, path, options);

        Console.WriteLine($"  Output: {path}");
        Console.WriteLine($"  Stage 1 produced {body.Length} characters of HTML from {Document.Length} characters of Markdown");
    }

    private const string Document = """
        # E-bike trial report

        Spokes City Bikes ran a twelve-week trial of 40 electric bikes from three stations. This report
        sums up what we learned. It is written in Markdown and printed through a custom HTML template.

        :::tip
        **Recommendation.** Roll out 200 e-bikes in 2027, starting with the hill stations, and add charging
        docks before the bikes arrive.
        :::

        ## What we set out to learn

        1. Do riders pay more for an e-bike?
        2. Which trips do e-bikes replace?
        3. What does charging cost us per trip?

        ## Results at a glance

        | Measure | Classic bikes | E-bikes | Change |
        |:--------|--------------:|--------:|-------:|
        | Trips per bike per day | 3.1 | 5.4 | +74% |
        | Average trip length | 2.8 km | 4.6 km | +64% |
        | Trips starting uphill | 9% | 31% | +22 pts |
        | Fare per trip | R 18.00 | R 27.50 | +53% |

        :::note
        Uphill trips are those that climb more than 40 m. Before the trial almost nobody rode up to Hill Park.
        :::

        ## Charging

        The trial used battery swaps by van. Each swap took about four minutes, and a van crew could swap
        about 70 batteries in a shift. That does not scale to 200 bikes.

        :::warning
        **Do not order the bikes before the docks.** Without charging docks the fleet needs three van crews
        a day, which costs more than the e-bike fares bring in.
        :::

        ## How the app picks a bike

        The app now prefers the bike with the most charge at the rider's dock:

        ```csharp
        Bike PickBike(Dock dock, Rider rider) =>
            dock.Bikes
                .Where(b => b.Type == rider.PreferredType)
                .OrderByDescending(b => b.BatteryPercent)
                .ThenBy(b => b.TripsToday)
                .First();
        ```

        ## The plan on one page

        The mind map below is drawn by Markmap from a plain Markdown outline, and the graph after it by
        Graphviz running in the browser, so neither needs a diagram server.
        """;

    /// <summary>A Markdown outline: Markmap turns its headings and list items into a mind map.</summary>
    private const string Outline = """
        # 2027 e-bike rollout
        ## Fleet
        - 200 e-bikes
        - 40 spare batteries
        - Child seats on 20
        ## Stations
        - Hill Park first
        - University second
        - Charging docks at 10 sites
        ## Riders
        - E-bike fare R 27.50
        - Student plan includes e-bikes
        - Live charge level in the app
        ## Operations
        - One swap crew
        - Weekly battery checks
        - Monthly report
        """;

    /// <summary>A Graphviz graph, drawn in the page by viz.js (Graphviz compiled to WebAssembly).</summary>
    private const string Dot = """
        digraph rollout {
          rankdir=LR;
          node [shape=box, style="rounded,filled", fontname="Helvetica", fontsize=11, fillcolor="#e8f0fb", color="#4a6fa5"];
          edge [color="#4a6fa5"];
          survey [label="Survey sites\nJan"];
          docks [label="Install charging docks\nFeb to Mar"];
          order [label="Order e-bikes\nJan"];
          deliver [label="Delivery\nMar"];
          train [label="Train staff\nApr"];
          launch [label="Public launch\nMay", fillcolor="#ffd8a8", color="#d9480f"];
          survey -> docks -> train;
          order -> deliver -> train;
          train -> launch;
        }
        """;

    private const string Template = """
        <!DOCTYPE html>
        <html lang="en">
        <head>
        <meta charset="utf-8">
        <title>E-bike trial report</title>
        <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/@highlightjs/cdn-assets@11.11.1/styles/github.min.css">
        <style>
          :root { --brand: #1f4e8c; --ink: #1d2330; --muted: #5b6475; }
          body { font-family: "Segoe UI", Helvetica, Arial, sans-serif; color: var(--ink); font-size: 10.5pt; line-height: 1.5; margin: 0; }
          h1 { color: var(--brand); font-size: 24pt; margin: 0 0 4pt; border-bottom: 3px solid var(--brand); padding-bottom: 4pt; }
          h2 { color: var(--brand); font-size: 14pt; margin: 18pt 0 6pt; break-after: avoid; }
          table { border-collapse: collapse; width: 100%; margin: 8pt 0; font-size: 10pt; }
          th { background: var(--brand); color: white; text-align: left; }
          th, td { padding: 5pt 8pt; border-bottom: 1px solid #d5dbe5; }
          tr:nth-child(even) td { background: #f3f6fb; }
          pre { background: #f6f8fa; border: 1px solid #d8dee4; border-radius: 6px; padding: 8pt 10pt; font-size: 9pt; break-inside: avoid; }
          pre code.hljs { background: transparent; padding: 0; }
          /* :::note, :::tip and :::warning become <div class="note"> and so on, with no styling of their own. */
          .note, .tip, .warning { border-left: 5px solid; border-radius: 4px; padding: 6pt 12pt; margin: 10pt 0; break-inside: avoid; }
          .note    { background: #e7f1ff; border-color: #3b82f6; }
          .tip     { background: #e6f7ed; border-color: #16a34a; }
          .warning { background: #fff4e5; border-color: #ea580c; }
          .note::before, .tip::before, .warning::before { display: block; font-weight: 700; font-size: 9pt; letter-spacing: .06em; margin-bottom: 2pt; }
          .note::before    { content: "NOTE";    color: #1d4ed8; }
          .tip::before     { content: "TIP";     color: #15803d; }
          .warning::before { content: "WARNING"; color: #c2410c; }
          .note p, .tip p, .warning p { margin: 2pt 0; }
          figure { margin: 10pt 0; break-inside: avoid; }
          figcaption { color: var(--muted); font-size: 9pt; font-style: italic; text-align: center; }
          /* A fixed size in mm, the width of the printed text area: the mind map is fitted to this box on
             screen, and a box sized in % would be a different width on screen and on paper. */
          #mindmap { width: 178mm; height: 95mm; display: block; }
          #graph svg { display: block; margin: 0 auto; max-width: 100%; height: auto; }
        </style>
        </head>
        <body>
        {{BODY}}

        <figure>
          <svg id="mindmap"></svg>
          <figcaption>Drawn by Markmap from a Markdown outline.</figcaption>
        </figure>
        <figure>
          <div id="graph"></div>
          <figcaption>Drawn by Graphviz (viz.js) in the browser.</figcaption>
        </figure>

        <pre hidden id="outline">{{OUTLINE}}</pre>
        <pre hidden id="dot">{{DOT}}</pre>

        <script type="module">
          try {
            const [{ default: hljs }, { Transformer }, { Markmap }, { instance }] = await Promise.all([
              import('https://cdn.jsdelivr.net/npm/@highlightjs/cdn-assets@11.11.1/es/highlight.min.js'),
              import('https://cdn.jsdelivr.net/npm/markmap-lib@0.18/+esm'),
              import('https://cdn.jsdelivr.net/npm/markmap-view@0.18/+esm'),
              import('https://cdn.jsdelivr.net/npm/@viz-js/viz@3/+esm'),
            ]);

            // Code highlighting: the converter keeps the language as class="language-csharp".
            hljs.highlightAll();

            // Mind map: measured with the final fonts, no animation, then fitted to its box.
            await document.fonts.ready;
            const { root } = new Transformer().transform(document.getElementById('outline').textContent);
            const markmap = Markmap.create('#mindmap', { duration: 0, autoFit: false, maxWidth: 260 }, root);
            await markmap.fit();

            // Graphviz: the source is compiled to SVG in the page.
            const viz = await instance();
            document.getElementById('graph').appendChild(viz.renderSVGElement(document.getElementById('dot').textContent));

            window.__ready = true;
          } catch (error) {
            window.__renderError = String(error && error.stack || error);
          }
        </script>
        </body>
        </html>
        """;
}
