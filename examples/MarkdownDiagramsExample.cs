// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using TrinePDF.Markdown;

namespace TrinePDF.Examples;

/// <summary>
/// PlantUML, Graphviz and other text diagram languages in Markdown, without a browser. Before converting,
/// the sample turns each diagram code block into an image link to a Kroki server, which draws the diagram
/// as a PNG; the lightweight converter fetches and embeds the images. The source stays under each diagram.
/// Needs network access to the Kroki server (https://kroki.io by default, or your own: set KROKI_URL).
/// The converter fetches remote images only from public addresses, so for a Kroki server on your own
/// network (localhost, 10.x, 192.168.x) the sample downloads each picture itself and embeds it as a data: URL.
/// </summary>
public static partial class MarkdownDiagramsExample
{
    /// <summary>The public Kroki server. Kroki is open source and runs in Docker, so you can host your own.</summary>
    private const string DefaultKrokiUrl = "https://kroki.io";

    /// <summary>Code block language → Kroki diagram type. Only types Kroki can draw as PNG are listed,
    /// because the lightweight converter embeds raster images (SVG needs full fidelity).</summary>
    private static readonly Dictionary<string, string> KrokiTypes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["plantuml"] = "plantuml",
        ["c4plantuml"] = "c4plantuml",
        ["dot"] = "graphviz",
        ["graphviz"] = "graphviz",
        ["ditaa"] = "ditaa",
        ["erd"] = "erd",
        ["vegalite"] = "vegalite",
    };

    public static void Run()
    {
        Console.WriteLine("=== Diagrams in Markdown through Kroki ===");

        string? ownServer = Environment.GetEnvironmentVariable("KROKI_URL");
        string krokiUrl = (ownServer ?? DefaultKrokiUrl).TrimEnd('/');
        Console.WriteLine($"  Kroki server: {krokiUrl}");

        // With the public server the converter fetches the pictures (remote images are off by default, so
        // they are switched on below). It refuses private and local addresses, a guard against documents
        // that point at internal services, so pictures from your own server are downloaded here instead:
        // the application trusts its own Kroki, and data: URLs are always embedded.
        bool embedHere = ownServer is not null;
        string markdown = WithDiagramImages(Document.Replace("{KROKI}", DefaultKrokiUrl), krokiUrl, embedHere, out int diagrams);
        Console.WriteLine($"  Diagram blocks turned into images: {diagrams}{(embedHere ? ", downloaded by the sample" : "")}");

        var options = MarkdownConversionOptions.Default
            .WithRemoteImageFetching(enabled: !embedHere, timeoutSeconds: 30, maxBytes: 5 * 1024 * 1024)
            .WithMargins(18, 18, 18, 18)
            .WithBodyFont("Helvetica", 10.5)
            .WithMetadata("Spokes City Bikes: text diagrams", "Spokes City Bikes");

        var path = Path.Combine(AppContext.BaseDirectory, "markdown_diagrams.pdf");
        var result = MarkdownToPdf.Convert(markdown, path, options);

        Console.WriteLine($"  Output: {path}");
        Console.WriteLine($"  {result.PageCount} pages, {result.ImagesEmbedded} images embedded, {result.ImagesSkipped} skipped, {result.ElapsedMilliseconds} ms");

        // A diagram the server could not draw (a syntax error is an HTTP 400) or a server that cannot be
        // reached shows as a bordered placeholder with the alt text, and is reported here.
        foreach (var warning in result.Warnings)
            Console.WriteLine($"  Warning: {warning}");
    }

    /// <summary>
    /// Puts an image of each diagram code block in front of the block. A block such as
    /// <c>```plantuml</c> becomes <c>![alt](https://kroki.io/plantuml/png/…)</c> followed by the original block.
    /// With <paramref name="embedHere"/> the picture is downloaded now and put in the link as a data: URL.
    /// </summary>
    private static string WithDiagramImages(string markdown, string krokiUrl, bool embedHere, out int count)
    {
        using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
        int found = 0;
        string result = DiagramFence().Replace(markdown, match =>
        {
            string language = match.Groups["lang"].Value;
            if (!KrokiTypes.TryGetValue(language, out var type))
                return match.Value;                       // an ordinary code block: leave it alone

            string source = match.Groups["body"].Value;
            string url = $"{krokiUrl}/{type}/png/{Encode(source)}";
            if (embedHere)
            {
                try
                {
                    url = "data:image/png;base64," + Convert.ToBase64String(http.GetByteArrayAsync(url).GetAwaiter().GetResult());
                }
                catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
                {
                    Console.WriteLine($"  Warning: {language} diagram not drawn: {ex.Message}");
                    return match.Value;               // keep the source; there is no picture to show
                }
            }
            found++;
            return $"![{language} diagram]({url})\n\n{match.Value}";
        });
        count = found;
        return result;
    }

    /// <summary>Kroki's GET form: the source compressed with zlib deflate, then base64 with URL-safe characters.</summary>
    private static string Encode(string source)
    {
        using var buffer = new MemoryStream();
        using (var zlib = new ZLibStream(buffer, CompressionLevel.Optimal))
            zlib.Write(Encoding.UTF8.GetBytes(source));
        return Convert.ToBase64String(buffer.ToArray()).Replace('+', '-').Replace('/', '_');
    }

    [GeneratedRegex(@"^```(?<lang>[A-Za-z0-9]+)[ \t]*\n(?<body>.*?)\n```[ \t]*$", RegexOptions.Multiline | RegexOptions.Singleline)]
    private static partial Regex DiagramFence();

    private const string Document = """
        # Text diagrams in Markdown

        Mermaid is not the only way to write a diagram as text. PlantUML, Graphviz, ditaa and several more
        are popular in engineering documentation. TrinePDF does not draw these languages itself, but a
        **Kroki** server does: it takes the diagram source in the URL and returns a picture.

        This sample finds every code block whose language Kroki knows, puts an image link to Kroki in
        front of it, and converts the Markdown with the lightweight renderer and remote images turned on.
        No browser is involved. Each diagram is followed by its source.

        | Code block | Kroki type | Used for |
        |:-----------|:-----------|:---------|
        | `plantuml` | plantuml | UML: sequence, activity, use case, mind maps |
        | `c4plantuml` | c4plantuml | C4 architecture diagrams |
        | `dot` | graphviz | Graphs of any kind: dependencies, knowledge graphs |
        | `ditaa` | ditaa | ASCII-art boxes turned into a drawing |
        | `erd` | erd | Entity-relationship diagrams |
        | `vegalite` | vegalite | Charts from a JSON specification |

        > **Your own server.** The public server at {KROKI} is fine for samples, but the diagram source
        > travels in the URL. For private documents run Kroki yourself (it ships as a Docker image) and
        > set the `KROKI_URL` environment variable before running the sample. The converter fetches
        > remote images only from public addresses, so for a server on your own network the sample
        > downloads each picture itself and embeds it in the Markdown as a `data:` URL.

        ## PlantUML: sequence diagram

        ```plantuml
        @startuml
        skinparam shadowing false
        actor Rider
        participant "Rider app" as App
        participant "Spokes API" as API
        database "Trips" as DB
        Rider -> App : Scan bike 4021
        App -> API : POST /rentals
        API -> DB : insert trip
        API --> App : rental started
        App --> Rider : Enjoy your ride
        @enduml
        ```

        ## PlantUML: activity diagram

        ```plantuml
        @startuml
        start
        :Rider docks the bike;
        if (Dock reports the lock closed?) then (yes)
          :End the trip;
          :Charge the fare;
        else (no)
          :Ask the rider to push harder;
          :Wait 30 seconds;
        endif
        :Send the receipt;
        stop
        @enduml
        ```

        ## PlantUML: mind map

        ```plantuml
        @startmindmap
        * Spokes 2027
        ** Fleet
        *** 200 e-bikes
        *** Child seats
        ** Stations
        *** 10 new sites
        *** Charging docks
        left side
        ** Riders
        *** Student plan
        *** Weekend pass
        ** App
        *** Live dock map
        @endmindmap
        ```

        ## C4 with PlantUML

        ```c4plantuml
        @startuml
        !include <C4/C4_Container>
        Person(rider, "Rider", "Rents bikes")
        System_Boundary(spokes, "Spokes platform") {
          Container(app, "Rider app", "Mobile")
          Container(api, "Spokes API", "C#")
          ContainerDb(db, "Trips", "PostgreSQL")
        }
        System_Ext(cards, "Card processor")
        Rel(rider, app, "Uses")
        Rel(app, api, "HTTPS")
        Rel(api, db, "Reads and writes")
        Rel(api, cards, "Charges")
        @enduml
        ```

        ## Graphviz: service dependencies

        ```dot
        digraph services {
          rankdir=LR;
          node [shape=box, style="rounded,filled",
                fillcolor="#e8f0fb", fontname="Helvetica"];
          app [label="Rider app"];
          ops [label="Operations console"];
          api [label="Spokes API", fillcolor="#cfe0f7"];
          db [label="Trips DB", shape=cylinder];
          queue [label="Dock messages", shape=box3d];
          pay [label="Payments"];
          app -> api; ops -> api;
          api -> db; api -> queue; api -> pay;
          queue -> api [style=dashed, label="status"];
        }
        ```

        ## Graphviz: a small knowledge graph

        ```dot
        graph knowledge {
          layout=neato; overlap=false; splines=true;
          node [shape=ellipse, style=filled, fontname="Helvetica", fontsize=11];
          "E-bikes" [fillcolor="#ffd8a8"];
          "Charging docks" [fillcolor="#c3fae8"];
          "Battery swaps" [fillcolor="#c3fae8"];
          "Hill Park" [fillcolor="#e9ecef"];
          "University" [fillcolor="#e9ecef"];
          "Student plan" [fillcolor="#d0bfff"];
          "Ride data" [fillcolor="#ffec99"];
          "E-bikes" -- "Charging docks";
          "E-bikes" -- "Battery swaps";
          "E-bikes" -- "Hill Park" [label="hills"];
          "University" -- "Student plan";
          "University" -- "Charging docks";
          "Ride data" -- "Hill Park";
          "Ride data" -- "University";
          "Ride data" -- "Student plan";
        }
        ```

        ## ditaa: boxes drawn in text

        ```ditaa
        +-------------+     +-------------+     +----------+
        | Rider app   |---->| Spokes API  |---->| Trips DB |
        |      cBLU   |     |     cGRE    |     | {s}      |
        +-------------+     +------+------+     +----------+
                                   |
                                   v
                            +-------------+
                            | Dock 17     |
                            |    cYEL     |
                            +-------------+
        ```

        ## erd: entity relationships

        ```erd
        [Rider]
        *id
        email
        plan

        [Trip]
        *id
        +rider_id
        +bike_id
        started
        minutes

        [Bike]
        *id
        type

        Rider 1--* Trip
        Bike 1--* Trip
        ```

        ## Vega-Lite: a chart from JSON

        ```vegalite
        {
          "$schema": "https://vega.github.io/schema/vega-lite/v5.json",
          "width": 420, "height": 180,
          "data": {"values": [
            {"month": "Jan", "trips": 22}, {"month": "Feb", "trips": 24},
            {"month": "Mar", "trips": 29}, {"month": "Apr", "trips": 33},
            {"month": "May", "trips": 38}, {"month": "Jun", "trips": 41},
            {"month": "Jul", "trips": 44}, {"month": "Aug", "trips": 45},
            {"month": "Sep", "trips": 40}, {"month": "Oct", "trips": 37},
            {"month": "Nov", "trips": 30}, {"month": "Dec", "trips": 26}
          ]},
          "mark": {"type": "bar", "color": "#4c78a8"},
          "encoding": {
            "x": {"field": "month", "type": "ordinal",
                  "sort": null, "title": null},
            "y": {"field": "trips", "type": "quantitative",
                  "title": "Trips (thousands)"}
          }
        }
        ```
        """;
}
