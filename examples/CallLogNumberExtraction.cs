// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Text;
using System.Text.RegularExpressions;
using TrinePDF.Reader;
using TrinePDF.TextExtraction;

namespace TrinePDF.Examples;

/// <summary>
/// Reads every phone number out of the 20-page call log made by <see cref="CallLogReport"/>, from whichever columns
/// hold them, on every page. Nothing is hard-coded about where the columns are: on each page the header row is
/// found, its headings give the column edges, every row below it is split into those columns, and a column whose
/// values look like phone numbers is collected. Dates, durations, extensions and costs are left out because they
/// do not look like phone numbers.
/// </summary>
public static partial class CallLogNumberExtraction
{
    /// <summary>One phone number found in the PDF.</summary>
    public sealed record PhoneNumber(int Page, int Row, string Column, string Text)
    {
        /// <summary>The number with only its digits and a leading +, for comparing and de-duplicating.</summary>
        public string Normalised => (Text.StartsWith('+') ? "+" : "") + new string(Text.Where(char.IsDigit).ToArray());
    }

    public static void Run()
    {
        Console.WriteLine("=== Phone Numbers From a 20-Page Call Log ===");

        // Make the call log and keep the calls it lists, to check what comes back.
        var (pdf, calls) = CallLogReport.Create();
        var pdfPath = Path.Combine(AppContext.BaseDirectory, "call_log.pdf");
        File.WriteAllBytes(pdfPath, pdf);
        Console.WriteLine($"  Created {pdfPath}");

        var numbers = ExtractPhoneNumbers(pdfPath);

        foreach (var column in numbers.GroupBy(n => n.Column))
            Console.WriteLine($"  Column \"{column.Key}\": {column.Count()} numbers on {column.Select(n => n.Page).Distinct().Count()} pages");
        Console.WriteLine($"  Distinct numbers: {numbers.Select(n => n.Normalised).Distinct().Count()}");
        Console.WriteLine("  First five:");
        foreach (var n in numbers.Take(5))
            Console.WriteLine($"    page {n.Page,2}, row {n.Row,2}, {n.Column,-15} {n.Text}");

        var csvPath = Path.Combine(AppContext.BaseDirectory, "call_log_numbers.csv");
        var csv = new StringBuilder("Page,Row,Column,Number,Normalised\n");
        foreach (var n in numbers)
            csv.Append($"{n.Page},{n.Row},{n.Column},{n.Text},{n.Normalised}\n");
        File.WriteAllText(csvPath, csv.ToString());
        Console.WriteLine($"  Saved to: {csvPath}");

        // Check against the calls the report was made from: every number, in page and row order.
        var expected = calls.SelectMany(c => c.ForwardedTo is null ? [c.NumberDialled] : new[] { c.NumberDialled, c.ForwardedTo }).ToList();
        var found = numbers.Select(n => n.Text).ToList();
        if (!expected.SequenceEqual(found))
        {
            int at = expected.Zip(found).TakeWhile(p => p.First == p.Second).Count();
            throw new InvalidOperationException(
                $"Expected {expected.Count} numbers, found {found.Count}; first difference at number {at + 1}.");
        }
        Console.WriteLine($"  Checked: all {expected.Count} numbers in the report were found, in order.");
    }

    /// <summary>Returns the phone numbers in a PDF's tables, page by page and row by row.</summary>
    public static List<PhoneNumber> ExtractPhoneNumbers(string pdfPath)
    {
        var reader = PdfReader.Open(pdfPath);
        var found = new List<PhoneNumber>();

        for (int page = 0; page < reader.PageCount; page++)
        {
            // Text pieces with their positions, in points from the bottom left corner of the page.
            var segments = reader.ExtractTextSegments(page);

            var columns = FindColumns(segments);
            if (columns.Count == 0)
                continue; // no table on this page

            double headerY = columns[0].Y;
            var rows = GroupIntoRows(segments.Where(s => s.Y < headerY - 1));

            // Split each row into the columns, then keep the columns whose values look like phone numbers.
            var table = rows.Select(row => columns.Select(c => CellText(row, c)).ToArray()).ToList();
            var phoneColumns = Enumerable.Range(0, columns.Count).Where(col =>
            {
                var values = table.Select(r => r[col]).Where(v => v.Length > 0).ToList();
                return values.Count > 0 && values.Count(IsPhoneNumber) * 2 >= values.Count;
            }).ToList();

            // Row by row, left to right: the order a person reads the log in.
            for (int row = 0; row < table.Count; row++)
            {
                foreach (int col in phoneColumns)
                {
                    if (IsPhoneNumber(table[row][col]))
                        found.Add(new PhoneNumber(page + 1, row + 1, columns[col].Name, table[row][col]));
                }
            }
        }
        return found;
    }

    private sealed record Column(string Name, double Left, double Right, double Y);

    // The header row is the line holding "Date & Time". A heading drawn as separate words is joined back together,
    // and each column runs from just before its heading to just before the next one.
    private static List<Column> FindColumns(List<TextSegment> segments)
    {
        var anchor = segments.FirstOrDefault(s => s.Text.StartsWith("Date", StringComparison.Ordinal));
        if (anchor is null)
            return [];

        var headings = new List<(string Text, double X, double End)>();
        foreach (var s in segments.Where(s => Math.Abs(s.Y - anchor.Y) < 1).OrderBy(s => s.X))
        {
            if (headings.Count > 0 && s.X - headings[^1].End < 4)
                headings[^1] = (headings[^1].Text + " " + s.Text, headings[^1].X, s.X + s.Width);
            else
                headings.Add((s.Text, s.X, s.X + s.Width));
        }

        return headings
            .Select((h, i) => new Column(h.Text, h.X - 2, i + 1 < headings.Count ? headings[i + 1].X - 2 : double.MaxValue, anchor.Y))
            .ToList();
    }

    private static List<List<TextSegment>> GroupIntoRows(IEnumerable<TextSegment> segments)
    {
        var rows = new List<List<TextSegment>>();
        foreach (var s in segments.OrderByDescending(s => s.Y))
        {
            if (rows.Count > 0 && Math.Abs(rows[^1][0].Y - s.Y) < 1.5)
                rows[^1].Add(s);
            else
                rows.Add([s]);
        }
        return rows;
    }

    private static string CellText(List<TextSegment> row, Column column) =>
        string.Join(" ", row.Where(s => s.X >= column.Left && s.X < column.Right).OrderBy(s => s.X).Select(s => s.Text.Trim()))
            .Trim();

    // An optional +, then digits with spaces, hyphens or brackets between them: 9 to 15 digits in all.
    // Dates and durations (colons), costs (a decimal point) and four-digit extensions do not match.
    private static bool IsPhoneNumber(string text) =>
        PhonePattern().IsMatch(text) && text.Count(char.IsDigit) is >= 9 and <= 15;

    [GeneratedRegex(@"^\+?\(?\d[\d\s\-()]*\d$")]
    private static partial Regex PhonePattern();
}
