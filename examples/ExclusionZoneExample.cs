// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates exclusion zones that prevent text from being rendered in specific regions.
/// Creates a sidebar zone and a header zone, then writes text that flows around both.
/// </summary>
public static class ExclusionZoneExample
{
    public static void Run()
    {
        Console.WriteLine("=== Exclusion Zone Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Exclusion Zone Example";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.SetAutoPageBreak(true, 25);
        doc.AddPage();

        // Title
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Exclusion Zone Example", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // ── Zone 1: Sidebar on the right side ─────────────────────────────
        const double sidebarX = 145;
        const double sidebarY = 40;
        const double sidebarW = 50;
        const double sidebarH = 80;

        // Draw a colored rectangle to visualize the sidebar zone
        doc.SetFillColor(230, 240, 255);
        doc.SetDrawColor(0, 80, 160);
        doc.SetLineWidth(0.4);
        doc.Rect(sidebarX, sidebarY, sidebarW, sidebarH, DrawStyle.StrokeAndFill);

        // Label the sidebar zone
        doc.SetFont("Helvetica", FontStyle.Bold, 9);
        doc.SetTextColor(0, 80, 160);
        doc.SetXY(sidebarX + 2, sidebarY + 2);
        doc.Cell(sidebarW - 4, 5, "EXCLUSION ZONE 1", align: TextAlign.Center);
        doc.SetXY(sidebarX + 2, sidebarY + 8);
        doc.SetFont("Helvetica", FontStyle.None, 8);
        doc.Cell(sidebarW - 4, 4, "(Sidebar region)", align: TextAlign.Center);
        doc.SetXY(sidebarX + 2, sidebarY + 13);
        doc.Cell(sidebarW - 4, 4, "Text flows around", align: TextAlign.Center);
        doc.SetXY(sidebarX + 2, sidebarY + 18);
        doc.Cell(sidebarW - 4, 4, "this area.", align: TextAlign.Center);

        // Register the exclusion zone
        doc.AddExclusionZone(sidebarX, sidebarY, sidebarW, sidebarH, name: "sidebar");

        // ── Write a long paragraph — text should flow around the zone ─────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetTextColor(0, 51, 102);
        doc.SetXY(15, 40);
        doc.Cell(120, 7, "Section 1: Text Flowing Around a Sidebar", newLine: true);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);

        const string paragraph1 =
            "This paragraph demonstrates how text automatically flows around an exclusion zone. " +
            "The sidebar on the right side of the page has been defined as a no-write region. " +
            "When the MultiCell layout engine encounters the exclusion zone, it advances the " +
            "cursor past the blocked area rather than rendering text inside it. This is useful " +
            "for creating complex page layouts where certain areas are reserved for images, " +
            "sidebars, pull quotes, or other design elements. The text continues normally " +
            "once it clears the exclusion zone boundary. Notice how the paragraph resumes " +
            "its full width after passing below the sidebar region. This feature works with " +
            "both MultiCell and FlowDocument layout engines.";

        doc.MultiCell(0, 5, paragraph1);
        doc.Ln(8);

        // ── Zone 2: A header/banner area in the middle ────────────────────
        double zone2Y = doc.GetY();
        const double zone2X = 15;
        const double zone2W = 180;
        const double zone2H = 20;

        // Draw a colored rectangle for the second zone
        doc.SetFillColor(255, 240, 220);
        doc.SetDrawColor(200, 120, 0);
        doc.SetLineWidth(0.4);
        doc.Rect(zone2X, zone2Y, zone2W, zone2H, DrawStyle.StrokeAndFill);

        // Label the second zone
        doc.SetFont("Helvetica", FontStyle.Bold, 10);
        doc.SetTextColor(200, 120, 0);
        doc.SetXY(zone2X + 5, zone2Y + 3);
        doc.Cell(zone2W - 10, 6, "EXCLUSION ZONE 2 — Banner / Header Area", align: TextAlign.Center);
        doc.SetFont("Helvetica", FontStyle.None, 8);
        doc.SetXY(zone2X + 5, zone2Y + 10);
        doc.Cell(zone2W - 10, 5, "This full-width zone blocks text from being placed here.", align: TextAlign.Center);

        // Register the second exclusion zone
        doc.AddExclusionZone(zone2X, zone2Y, zone2W, zone2H, name: "banner");

        // ── Write more text that avoids both zones ────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetTextColor(0, 51, 102);
        doc.SetXY(15, zone2Y);
        doc.Cell(0, 7, "Section 2: Text Avoiding Both Zones", newLine: true);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);

        const string paragraph2 =
            "This second paragraph is written at the same Y position as the banner zone above. " +
            "The exclusion zone manager detects the overlap and pushes the text cursor below " +
            "the blocked region. Both the sidebar zone (if still in range) and the banner zone " +
            "are respected simultaneously. This demonstrates that multiple exclusion zones can " +
            "coexist on the same page and the layout engine correctly navigates around all of " +
            "them. Exclusion zones can optionally be named, making them easy to remove later " +
            "with RemoveExclusionZone(name) when they are no longer needed.";

        doc.MultiCell(0, 5, paragraph2);
        doc.Ln(5);

        // ── Summary legend ────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Italic, 9);
        doc.SetTextColor(100, 100, 100);
        doc.MultiCell(0, 5,
            "Legend: Blue rectangle = sidebar exclusion zone. Orange rectangle = banner " +
            "exclusion zone. Body text flows around both zones automatically.");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "exclusion_zone_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
