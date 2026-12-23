// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Lists;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates ordered, unordered, and nested lists with various marker types.
/// </summary>
public static class ListsExample
{
    public static void Run()
    {
        Console.WriteLine("=== Lists Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.Cell(0, 10, "Lists Example", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        // ── Unordered list ─────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "Unordered List:", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.AddUnorderedList("Apples", "Bananas", "Cherries", "Dates");
        doc.Ln(5);

        // ── Ordered list ───────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "Ordered List:", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.AddOrderedList("Preheat oven", "Mix ingredients", "Pour into pan", "Bake for 25 minutes");
        doc.Ln(5);

        // ── Roman numerals ─────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "Roman Numeral List:", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        var romanList = new PdfList { Type = ListType.Roman };
        romanList.Items.Add(new ListItem { Content = "Introduction" });
        romanList.Items.Add(new ListItem { Content = "Methods" });
        romanList.Items.Add(new ListItem { Content = "Results" });
        romanList.Items.Add(new ListItem { Content = "Conclusion" });
        doc.AddList(romanList);
        doc.Ln(5);

        // ── Nested list ────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "Nested List:", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        var nested = new PdfList { Type = ListType.Numeric };
        nested.Items.Add(new ListItem
        {
            Content = "Fruits",
            SubList = new PdfList
            {
                Type = ListType.Bullet,
                Items =
                {
                    new ListItem { Content = "Apple" },
                    new ListItem { Content = "Orange" },
                    new ListItem
                    {
                        Content = "Berries",
                        SubList = new PdfList
                        {
                            Type = ListType.Dash,
                            Items =
                            {
                                new ListItem { Content = "Strawberry" },
                                new ListItem { Content = "Blueberry" }
                            }
                        }
                    }
                }
            }
        });
        nested.Items.Add(new ListItem { Content = "Vegetables" });
        doc.AddList(nested);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "lists.pdf");
        doc.Save(outputPath);
        Console.WriteLine($"  Generated {doc.Pages.Count} page(s)");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
