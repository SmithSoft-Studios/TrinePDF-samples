// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Text.RegularExpressions;
using TrinePDF.Core;
using TrinePDF.Markdown;
using TrinePDF.Reader;

namespace TrinePDF.Examples;

/// <summary>
/// Turns a small vault of linked notes, written in Markdown with [[wikilinks]] and #tags as note-taking apps
/// write them, into one PDF. The first page is a knowledge graph drawn by TrinePDF: one circle per note, sized
/// by its links and coloured by its tag, with a line for every link. Click a circle to open that note. Each
/// note has a bookmark, its wikilinks are highlighted, and it ends with the notes that link to it.
/// </summary>
public static partial class MarkdownNotesExample
{
    private sealed record Note(string Title, string Markdown)
    {
        public List<string> Links { get; } = [];
        public List<string> Tags { get; } = [];
        public List<string> Backlinks { get; } = [];
        public int PageIndex { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Radius => 4 + 1.1 * (Links.Count + Backlinks.Count);
    }

    // One colour per tag, used for the circles, the legend and the tags in the notes.
    private static readonly (string Tag, int R, int G, int B)[] TagColours =
    [
        ("project", 37, 99, 175),
        ("research", 192, 86, 33),
        ("design", 124, 58, 160),
        ("engineering", 22, 128, 92),
        ("planning", 180, 132, 20),
        ("meeting", 100, 112, 128),
    ];

    public static void Run()
    {
        Console.WriteLine("=== Linked Notes and a Knowledge Graph ===");

        var notes = Vault.Select(v => new Note(v.Title, v.Markdown)).ToList();
        var byTitle = notes.ToDictionary(n => n.Title, StringComparer.OrdinalIgnoreCase);

        // 1. Read the links and tags out of every note, then work out the backlinks.
        foreach (var note in notes)
        {
            foreach (Match m in WikiLink().Matches(note.Markdown))
            {
                string target = m.Groups["target"].Value.Trim();
                if (!byTitle.ContainsKey(target))
                    throw new InvalidOperationException($"'{note.Title}' links to a note that does not exist: {target}");
                if (!note.Links.Contains(target, StringComparer.OrdinalIgnoreCase) && target != note.Title)
                    note.Links.Add(byTitle[target].Title);
            }
            note.Tags.AddRange(Tag().Matches(note.Markdown).Select(m => m.Groups["tag"].Value).Distinct());
        }
        foreach (var note in notes)
            foreach (string target in note.Links)
                byTitle[target].Backlinks.Add(note.Title);

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Project Lighthouse: team notes";
        var warnings = new List<string>();

        // 2. Each note is converted on its own by MarkdownToPdf, then its pages are placed into this document as
        //    imported pages. That keeps the Markdown styling and puts every note, bookmark and link in one PDF.
        var options = MarkdownConversionOptions.Default
            .WithMargins(top: 24, bottom: 20, left: 22, right: 22)
            .WithBodyFont("Helvetica", 10.5);
        var converted = notes.Select(note =>
        {
            var result = MarkdownToPdf.ConvertToBytes(Prepare(note), options);
            warnings.AddRange(result.Warnings.Select(w => $"{note.Title}: {w}"));
            return PdfReader.Open(result.OutputBytes!);
        }).ToList();

        // The graph is drawn after the notes and then moved to the front, so until then its index is the
        // page after the last note.
        int graphPage = converted.Sum(r => r.PageCount);

        foreach (var (note, reader) in notes.Zip(converted))
        {
            for (int page = 0; page < reader.PageCount; page++)
            {
                doc.AddPage();
                if (page == 0)
                {
                    note.PageIndex = doc.Pages.Count - 1;
                    doc.Bookmark(note.Title);
                }
                doc.DrawFormXObject(doc.ImportPageAsFormXObject(reader, page), 0, 0, 210, 297);

                // A way back to the graph, in the top margin of every note page.
                doc.SetFont("Helvetica", FontStyle.None, 8.5);
                doc.SetTextColor(29, 78, 216);
                doc.SetXY(150, 9);
                doc.Cell(38, 5, "Back to the graph", align: TextAlign.Right);
                doc.InternalLink(150, 9, 38, 5, graphPage);
            }
        }

        // 3. The graph page goes on the end, then moves to the front. MovePage keeps every bookmark and every
        //    link pointing at the same page, so the links drawn on the graph still open the right notes.
        DrawGraph(doc, notes);
        doc.MovePage(doc.Pages.Count - 1, 0);

        string path = Path.Combine(AppContext.BaseDirectory, "markdown_notes.pdf");
        doc.Save(path);

        Console.WriteLine($"  {notes.Count} notes, {notes.Sum(n => n.Links.Count)} links, {doc.Pages.Count} pages");
        foreach (var note in notes)
            Console.WriteLine($"    {note.Title,-22} links to {note.Links.Count}, linked from: "
                + (note.Backlinks.Count == 0 ? "(nothing)" : string.Join(", ", note.Backlinks)));
        foreach (string warning in warnings)
            Console.WriteLine($"  Warning: {warning}");
        Console.WriteLine($"  Saved: {path}");
    }

    /// <summary>
    /// Rewrites one note's Markdown so it reads well in print: [[Note]] and [[Note|alias]] become highlighted
    /// text with an arrow, #tags take their tag's colour, and a "Linked from" line goes at the end.
    /// </summary>
    private static string Prepare(Note note)
    {
        string text = WikiLink().Replace(note.Markdown, m =>
        {
            string shown = m.Groups["alias"].Success ? m.Groups["alias"].Value : m.Groups["target"].Value;
            return $"<span style=\"color:#1d4ed8\"><b>&#187; {shown}</b></span>";
        });
        text = Tag().Replace(text, m =>
        {
            var (_, r, g, b) = ColourOf(m.Groups["tag"].Value);
            return $"<span style=\"color:#{r:x2}{g:x2}{b:x2}\">#{m.Groups["tag"].Value}</span>";
        });
        string linkedFrom = note.Backlinks.Count == 0 ? "nothing yet" : string.Join(", ", note.Backlinks);
        return text + $"\n\n---\n\n*Linked from:* {linkedFrom}\n";
    }

    private static (string Tag, int R, int G, int B) ColourOf(string tag) =>
        Array.Find(TagColours, c => c.Tag == tag) is { Tag: not null } found ? found : ("other", 120, 120, 120);

    /// <summary>Lays the notes out with a seeded force-directed layout and draws them on a landscape page.</summary>
    private static void DrawGraph(PdfDocument doc, List<Note> notes)
    {
        doc.AddPage(PageOrientation.Landscape);
        doc.Bookmark("Knowledge graph");

        const double left = 25, top = 38, width = 200, height = 150;     // the area the circles may use
        Layout(notes, width, height);

        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(20, 30, 45);
        doc.SetXY(20, 14);
        doc.Cell(0, 9, "Project Lighthouse: knowledge graph", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(90, 100, 115);
        doc.SetX(20);
        doc.Cell(0, 6, $"{notes.Count} notes and {notes.Sum(n => n.Links.Count)} links. "
            + "Each circle is a note, sized by its links. Click one to open it.", newLine: true);

        // Links first, so the circles sit on top of them.
        var byTitle = notes.ToDictionary(n => n.Title);
        doc.SetDrawColor(170, 180, 195);
        doc.SetLineWidth(0.35);
        foreach (var note in notes)
            foreach (string target in note.Links)
                doc.Line(left + note.X, top + note.Y, left + byTitle[target].X, top + byTitle[target].Y);

        foreach (var note in notes)
        {
            double cx = left + note.X, cy = top + note.Y, r = note.Radius;
            var (_, red, green, blue) = ColourOf(note.Tags.FirstOrDefault() ?? "");
            doc.SetFillColor(red, green, blue);
            doc.SetDrawColor(255, 255, 255);
            doc.SetLineWidth(0.8);
            doc.Circle(cx, cy, r, DrawStyle.StrokeAndFill);

            doc.SetFont("Helvetica", FontStyle.Bold, 8.5);
            doc.SetTextColor(30, 40, 55);
            double labelWidth = doc.GetStringWidth(note.Title) + 2;
            doc.SetXY(cx - labelWidth / 2, cy + r + 0.8);
            doc.Cell(labelWidth, 4, note.Title, align: TextAlign.Center);

            // A link over the circle and its label opens the note's page.
            doc.InternalLink(cx - Math.Max(r, labelWidth / 2), cy - r, 2 * Math.Max(r, labelWidth / 2), 2 * r + 5, note.PageIndex);
        }

        // The legend: one swatch per tag that a note uses first.
        double y = 50;
        doc.SetFont("Helvetica", FontStyle.Bold, 10);
        doc.SetTextColor(30, 40, 55);
        doc.SetXY(240, y - 9);
        doc.Cell(40, 6, "Tags");
        doc.SetFont("Helvetica", FontStyle.None, 9.5);
        foreach (var (tag, r, g, b) in TagColours)
        {
            int count = notes.Count(n => n.Tags.FirstOrDefault() == tag);
            doc.SetFillColor(r, g, b);
            doc.Circle(243, y, 2.4, DrawStyle.Fill);
            doc.SetXY(248, y - 2.5);
            doc.Cell(40, 5, $"#{tag}  ({count})");
            y += 8;
        }
        doc.SetTextColor(90, 100, 115);
        doc.SetFont("Helvetica", FontStyle.Italic, 8.5);
        doc.SetXY(240, y + 4);
        doc.MultiCell(45, 4.2, "A note takes the colour of its first tag. Lines are [[wikilinks]] between notes.");
    }

    /// <summary>
    /// A small Fruchterman-Reingold layout: linked notes pull together, all notes push apart, and the
    /// movement cools each round. The random start uses a fixed seed, so the picture is the same every run.
    /// </summary>
    private static void Layout(List<Note> notes, double width, double height)
    {
        var random = new Random(7);
        foreach (var note in notes)
        {
            note.X = width * (0.25 + 0.5 * random.NextDouble());
            note.Y = height * (0.25 + 0.5 * random.NextDouble());
        }
        var byTitle = notes.ToDictionary(n => n.Title);
        double k = Math.Sqrt(width * height / notes.Count) * 0.75;   // the ideal distance between notes
        double temperature = width / 8;

        for (int round = 0; round < 400; round++)
        {
            var force = notes.ToDictionary(n => n, _ => (X: 0.0, Y: 0.0));
            foreach (var a in notes)
                foreach (var b in notes)
                {
                    if (a == b) continue;
                    double dx = a.X - b.X, dy = a.Y - b.Y, d = Math.Max(Math.Sqrt(dx * dx + dy * dy), 0.01);
                    double push = k * k / d;
                    force[a] = (force[a].X + dx / d * push, force[a].Y + dy / d * push);
                }
            foreach (var a in notes)
                foreach (var b in a.Links.Select(t => byTitle[t]))
                {
                    double dx = a.X - b.X, dy = a.Y - b.Y, d = Math.Max(Math.Sqrt(dx * dx + dy * dy), 0.01);
                    double pull = d * d / k;
                    force[a] = (force[a].X - dx / d * pull, force[a].Y - dy / d * pull);
                    force[b] = (force[b].X + dx / d * pull, force[b].Y + dy / d * pull);
                }
            foreach (var note in notes)
            {
                var (fx, fy) = force[note];
                double length = Math.Max(Math.Sqrt(fx * fx + fy * fy), 0.01);
                double step = Math.Min(length, temperature);
                double margin = note.Radius + 4;
                note.X = Math.Clamp(note.X + fx / length * step, margin, width - margin);
                note.Y = Math.Clamp(note.Y + fy / length * step, margin, height - margin - 5);
            }
            temperature = Math.Max(temperature * 0.985, 0.2);
        }
    }

    [GeneratedRegex(@"\[\[(?<target>[^\]|]+)(\|(?<alias>[^\]]+))?\]\]")]
    private static partial Regex WikiLink();

    // A tag is # and a word at the start of a line or after a space; "# Heading" has a space, so it is not one.
    [GeneratedRegex(@"(?<=^|\s)#(?<tag>[a-z][a-z0-9-]*)", RegexOptions.Multiline)]
    private static partial Regex Tag();

    // The vault: a small team's notes about a fictional offline survey app. Every name is made up.
    private static readonly (string Title, string Markdown)[] Vault =
    [
        ("Lighthouse", """
            # Lighthouse

            #project

            Lighthouse is a field survey app for teams that work where there is no signal. It lets a
            surveyor fill in forms, take photos and mark points on a map, then sends everything when the
            phone is back online.

            Start here:

            - [[Goals]] says what we are trying to achieve.
            - [[Field Survey App]] is the design.
            - [[Pilot Plan]] covers the first real use.
            - [[Risks]] lists what could go wrong.
            """),
        ("Goals", """
            # Goals

            #project

            What [[Lighthouse]] has to get right, in order:

            1. A survey never loses data, even when the battery dies mid-form.
            2. A new surveyor is productive within ten minutes.
            3. The office sees results the same day the phone finds a signal.

            Goal 1 drives the work on [[Offline Sync]]. Goal 2 came out of the
            [[User Interviews|interviews]].
            """),
        ("Field Survey App", """
            # Field Survey App

            #design

            The app has three screens: **Forms**, **Map** and **Outbox**. The outbox shows what is waiting
            to be sent, so nobody has to guess.

            | Screen | Works offline | Notes                     |
            | ------ | :-----------: | ------------------------- |
            | Forms  | yes           | Saves after every field   |
            | Map    | yes           | Needs [[Map Tiles]]       |
            | Outbox | yes           | Sends via [[Offline Sync]]|

            Designed for the people in [[Personas]].
            """),
        ("Offline Sync", """
            # Offline Sync

            #engineering

            Every change is written to a local journal first, then sent in order when a connection appears.
            The server answers with the journal position it has stored, so a dropped connection simply
            resumes.

            ```text
            phone journal  ->  upload batch  ->  server ack (position 1042)
            ```

            Two people can edit the same record offline; see [[Conflict Resolution]].
            """),
        ("Conflict Resolution", """
            # Conflict Resolution

            #engineering

            When two edits meet, the newest edit wins **per field**, not per record, so a photo added by one
            surveyor and a note added by another both survive.

            - [x] Per-field timestamps
            - [x] Keep both photos
            - [ ] Show the surveyor what changed

            Raised in the [[Weekly Sync 2026-11-30]].
            """),
        ("Map Tiles", """
            # Map Tiles

            #engineering

            Tiles for the survey area are downloaded before a trip. A 20 km square at street level is about
            180 MB, which is why the [[Pilot Plan]] asks for phones with 64 GB of storage.

            > Download over Wi-Fi the night before. Mobile data in the field is slow and expensive.
            """),
        ("User Interviews", """
            # User Interviews

            #research

            We spoke to nine surveyors in three teams. What we heard most:

            1. "I write it on paper first, because the app might lose it."
            2. "I never know if it was sent."
            3. "Training takes a whole day."

            These became the [[Goals]] and the [[Personas]].
            """),
        ("Personas", """
            # Personas

            #research #design

            **Thandi, team lead.** Plans the routes and checks the results each evening.

            **Pieter, surveyor.** Out all day, often with no signal, wants the app to stay out of the way.

            Both appear in the [[Field Survey App]] design reviews.
            """),
        ("Pilot Plan", """
            # Pilot Plan

            #planning

            Four weeks with one team of six, from 11 January 2027.

            | Week | Focus                          |
            | ---: | ------------------------------ |
            | 1    | Training and [[Map Tiles]]     |
            | 2-3  | Real surveys, daily check-ins  |
            | 4    | Review against the [[Goals]]   |

            Watch the [[Risks]] list during the pilot.
            """),
        ("Risks", """
            # Risks

            #planning

            | Risk                       | Likelihood | What we do                      |
            | -------------------------- | :--------: | ------------------------------- |
            | Phones run out of storage  | medium     | Smaller [[Map Tiles]] packs     |
            | Two edits clash            | low        | [[Conflict Resolution]]         |
            | Surveyors go back to paper | medium     | Clear outbox, short training    |
            """),
        ("Weekly Sync 2026-11-30", """
            # Weekly Sync 2026-11-30

            #meeting

            Present: Thandi, Pieter, Lerato, Sam.

            - Sync is stable across 2,000 test edits ([[Offline Sync]]).
            - Decided: newest edit wins per field ([[Conflict Resolution]]).
            - Next: confirm the [[Pilot Plan]] dates with the team.
            """),
    ];
}
