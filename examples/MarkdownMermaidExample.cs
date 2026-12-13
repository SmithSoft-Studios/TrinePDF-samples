// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Markdown;
using TrinePDF.Merge;

namespace TrinePDF.Examples;

/// <summary>
/// A gallery of Mermaid diagrams written in Markdown: one of each diagram type, all about a fictional
/// city bike-share scheme, drawn by headless Chromium. Then a small set of diagrams in each Mermaid
/// theme and in the hand-drawn look, merged into one PDF.
/// Needs a browser (Chromium is downloaded on first run) and network access for the Mermaid script.
/// </summary>
public static class MarkdownMermaidExample
{
    public static void Run()
    {
        Console.WriteLine("=== Mermaid Diagrams in Markdown ===");

        // Full fidelity sends the HTML to Chromium; Mermaid rendering turns ```mermaid blocks into diagrams.
        var options = MarkdownConversionOptions.Default
            .WithFullFidelity(true)
            .WithMermaidRendering(true)
            .WithMargins(15, 15, 15, 15)
            .WithMetadata("Spokes City Bikes: diagrams", "Spokes City Bikes");

        // One session keeps one browser for every document converted with these options.
        using (var session = new MarkdownConversionSession(options))
        {
            var path = Path.Combine(AppContext.BaseDirectory, "markdown_mermaid_gallery.pdf");
            var result = session.Convert(Gallery, path);
            Report("Gallery", path, result);
        }

        // The same three diagrams in each theme, then in the hand-drawn look. Each style is its own
        // options object, so each gets its own session; the pages are merged into one PDF.
        var styles = new (string Name, MermaidTheme Theme, MermaidLook Look)[]
        {
            ("Default theme", MermaidTheme.Default, MermaidLook.Classic),
            ("Forest theme", MermaidTheme.Forest, MermaidLook.Classic),
            ("Dark theme", MermaidTheme.Dark, MermaidLook.Classic),
            ("Neutral theme", MermaidTheme.Neutral, MermaidLook.Classic),
            ("Hand-drawn look", MermaidTheme.Default, MermaidLook.HandDrawn),
        };

        var merger = new PdfMerger();
        foreach (var (name, theme, look) in styles)
        {
            var styleOptions = options.WithMermaidTheme(theme).WithMermaidLook(look);
            using var session = new MarkdownConversionSession(styleOptions);
            var result = session.ConvertToBytes(StyleSampler(name, theme, look));
            Report(name, null, result);
            merger.AddDocument(result.OutputBytes!);
        }

        var stylesPath = Path.Combine(AppContext.BaseDirectory, "markdown_mermaid_styles.pdf");
        merger.Save(stylesPath);
        Console.WriteLine($"  Styles merged: {stylesPath}");
    }

    private static void Report(string label, string? path, MarkdownConversionResult result)
    {
        Console.WriteLine($"  {label}: {result.PageCount} page(s), {result.ElapsedMilliseconds} ms{(path is null ? "" : $", {path}")}");

        // A Mermaid syntax error, a script that failed to load or a timeout makes the converter fall back
        // to the lightweight renderer, where diagrams stay code blocks. The reason is in the warnings.
        foreach (var warning in result.Warnings)
            Console.WriteLine($"    Warning: {warning}");
    }

    private const string Gallery = """
        # Spokes City Bikes in diagrams

        Spokes is a fictional bike-share scheme with 40 docking stations. Every diagram in this document
        is a fenced code block marked `mermaid`; TrinePDF hands the page to Chromium, Mermaid draws the
        diagrams, and the result is printed to PDF. The source is plain text, so it lives in version
        control next to the rest of the documentation.

        ## Flowchart

        ```mermaid
        flowchart LR
            Unlock[Scan the QR code]
            Paid{Card on file?}
            Pay[Add a card]
            Ride((Ride))
            Dock[Return to any dock]
            Unlock --> Paid
            Paid -->|Yes| Ride
            Paid -->|No| Pay
            Pay --> Ride
            Ride --> Dock
        ```

        *Flowchart: renting a bike. Diamond nodes are declared on their own line before the edges use them.*

        ## Sequence diagram

        ```mermaid
        sequenceDiagram
            autonumber
            actor Rider
            participant App
            participant API as Spokes API
            participant Dock as Dock 17
            Rider->>App: Scan bike 4021
            App->>API: POST /rentals
            API->>Dock: Release bike 4021
            Dock-->>API: Released
            API-->>App: Rental started 08:42
            App-->>Rider: Enjoy your ride
        ```

        *How the app, the server and the dock agree that a ride has started.*

        ## Class diagram

        ```mermaid
        classDiagram
            class Bike {
              +int Number
              +BikeType Type
              +int BatteryPercent
              +Unlock()
            }
            class Dock {
              +string Name
              +int Capacity
              +Release(Bike bike)
            }
            class Rider {
              +string Email
              +Plan Plan
            }
            class Trip {
              +DateTime Start
              +DateTime End
              +decimal Fare()
            }
            Dock "1" o-- "0..*" Bike : holds
            Rider "1" --> "0..*" Trip : takes
            Trip "1" --> "1" Bike : uses
        ```

        *The main types in the rental service.*

        ## State diagram

        ```mermaid
        stateDiagram-v2
            [*] --> Docked
            Docked --> InUse : unlocked
            InUse --> Docked : returned
            InUse --> Lost : no signal for 24 h
            Docked --> Repair : fault reported
            Repair --> Docked : fixed
            Lost --> Repair : found
            Repair --> [*] : scrapped
        ```

        *The life of one bike.*

        ## Entity-relationship diagram

        ```mermaid
        erDiagram
            RIDER ||--o{ TRIP : takes
            BIKE ||--o{ TRIP : "used for"
            STATION ||--o{ TRIP : "starts at"
            STATION ||--o{ BIKE : docks
            RIDER {
              int id PK
              string email
              string plan
            }
            TRIP {
              int id PK
              int rider_id FK
              int bike_id FK
              datetime started
              int minutes
            }
            BIKE {
              int id PK
              string type
            }
            STATION {
              int id PK
              string name
              int capacity
            }
        ```

        *The trips database.*

        ## Gantt chart

        ```mermaid
        gantt
            title E-bike rollout 2027
            dateFormat YYYY-MM-DD
            axisFormat %d %b
            section Stations
            Survey sites          :done,    s1, 2027-01-11, 21d
            Install chargers      :active,  s2, after s1, 35d
            section Fleet
            Order 200 e-bikes     :         f1, 2027-01-18, 14d
            Delivery              :         f2, after f1, 42d
            section Launch
            Staff training        :         l1, after s2, 10d
            Public launch         :milestone, l2, after l1, 0d
        ```

        *The plan for adding electric bikes.*

        ## Pie chart

        ```mermaid
        pie showData
            title Trips by plan, October
            "Annual" : 18240
            "Monthly" : 9310
            "Day pass" : 6125
            "Pay as you go" : 3980
        ```

        *Who rides most.*

        ## User journey

        ```mermaid
        journey
            title A commuter's first week
            section Monday
              Find a bike: 4: Rider
              Ride to work: 5: Rider
            section Wednesday
              Dock is full: 1: Rider
            section Friday
              Buys an annual plan: 5: Rider
        ```

        *How a new rider felt through their first week (1 = unhappy, 5 = delighted).*

        ## Git graph

        ```mermaid
        gitGraph
            commit id: "v3.0"
            branch feature/e-bikes
            checkout feature/e-bikes
            commit id: "battery level"
            commit id: "charging docks"
            checkout main
            commit id: "fix receipts"
            merge feature/e-bikes id: "v3.1"
            branch hotfix
            commit id: "map tiles"
            checkout main
            merge hotfix id: "v3.1.1"
        ```

        *How the app's e-bike feature reached a release.*

        ## Mind map

        ```mermaid
        mindmap
          root((More riders))
            Price
              Student plan
              Weekend pass
            Coverage
              New stations
              Bigger docks
            Bikes
              E-bikes
              Child seats
            App
              Live dock map
              Ride history
        ```

        *Ideas from the planning workshop.*

        ## Timeline

        ```mermaid
        timeline
            title Spokes so far
            2022 : Pilot with 5 stations
            2023 : 20 stations
            2024 : 1 million trips
            2026 : First e-bikes
        ```

        *Milestones.*

        ## Quadrant chart

        ```mermaid
        quadrantChart
            title Where to add docks next
            x-axis Low demand --> High demand
            y-axis Hard to build --> Easy to build
            quadrant-1 Build now
            quadrant-2 Plan
            quadrant-3 Skip
            quadrant-4 Negotiate
            Station Square: [0.82, 0.78]
            Harbour Road: [0.68, 0.35]
            University: [0.91, 0.62]
            Hill Park: [0.25, 0.30]
            Market: [0.55, 0.85]
            Airport Link: [0.40, 0.15]
        ```

        *Candidate sites rated by demand and by how easy the site is to build on.*

        ## XY chart

        ```mermaid
        xychart-beta
            title "Trips per month, 2026 (thousands)"
            x-axis [Jan, Feb, Mar, Apr, May, Jun, Jul, Aug, Sep, Oct, Nov, Dec]
            y-axis "Trips" 0 --> 50
            bar [22, 24, 29, 33, 38, 41, 44, 45, 40, 37, 30, 26]
            line [22, 24, 29, 33, 38, 41, 44, 45, 40, 37, 30, 26]
        ```

        *Bars and a line over the same data.*

        ## Sankey diagram

        ```mermaid
        sankey-beta
        Annual plans,Income,182
        Monthly plans,Income,93
        Day passes,Income,61
        Pay as you go,Income,40
        City grant,Income,120
        Income,Bikes and repairs,168
        Income,Staff,152
        Income,Stations,96
        Income,App and payments,44
        Income,Reserve,36
        ```

        *Where the money came from and where it went in 2026, in thousands of rand: each band is as wide as the amount it carries.*

        ## Block diagram

        ```mermaid
        block-beta
            columns 3
            App["Rider app"] Web["Web site"] Ops["Operations console"]
            space:3
            API["Spokes API"]:3
            space:3
            DB[("Trips database")] Queue["Dock messages"] Pay["Payments"]
            App --> API
            Web --> API
            Ops --> API
            API --> DB
            API --> Queue
            API --> Pay
        ```

        *The system at a glance.*

        ## C4 context diagram

        ```mermaid
        C4Context
            title Spokes system context
            Person(rider, "Rider", "Rents and returns bikes")
            System(spokes, "Spokes platform", "App, API and docks")
            System_Ext(bank, "Card processor", "Takes payments")
            System_Ext(maps, "Map provider", "Map tiles and routes")
            Rel(rider, spokes, "Uses")
            Rel(spokes, bank, "Charges cards")
            Rel(spokes, maps, "Fetches maps")
        ```

        *Who and what the platform talks to.*
        """;

    private static string StyleSampler(string name, MermaidTheme theme, MermaidLook look)
    {
        // The dark theme draws light lines and text for a dark page, so its diagrams go on a dark panel.
        // HTML blocks in Markdown pass through to the page; the blank lines let Markdown inside them work.
        bool dark = theme == MermaidTheme.Dark;
        string open = dark
            ? "<div style=\"background:#1f2430; padding:8mm 6mm; border-radius:4mm\">"
            : "<div>";
        string note = look == MermaidLook.HandDrawn
            ? "Mermaid draws flowcharts and state diagrams by hand; other diagram types keep their usual look."
            : "";

        return $$"""
            # {{name}}

            `MermaidTheme.{{theme}}` and `MermaidLook.{{look}}`. {{note}}

            {{open}}

            ```mermaid
            flowchart LR
                Unlock[Scan the QR code]
                Paid{Card on file?}
                Pay[Add a card]
                Ride((Ride))
                Unlock --> Paid
                Paid -->|Yes| Ride
                Paid -->|No| Pay
                Pay --> Ride
            ```

            ```mermaid
            sequenceDiagram
                actor Rider
                participant App
                participant API as Spokes API
                Rider->>App: Scan bike 4021
                App->>API: POST /rentals
                API-->>App: Rental started
                App-->>Rider: Enjoy your ride
            ```

            <div style="width:62%; margin:0 auto">

            ```mermaid
            pie
                title Trips by plan
                "Annual" : 18240
                "Monthly" : 9310
                "Day pass" : 6125
                "Pay as you go" : 3980
            ```

            </div>

            </div>
            """;
    }
}
