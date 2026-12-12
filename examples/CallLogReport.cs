// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Globalization;
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Tables;

namespace TrinePDF.Examples;

/// <summary>
/// A 20-page landscape call log: one table per page, with the date and time, the number dialled, the duration, the
/// extension the call came from, the call type, the number a call was forwarded to and the cost. The data is
/// fictitious and comes from a fixed seed, so every run produces the same document.
/// <see cref="CallLogNumberExtraction"/> reads the phone numbers back out of it.
/// </summary>
public static class CallLogReport
{
    public const int PageCount = 20;
    public const int RowsPerPage = 22;

    /// <summary>One row of the log.</summary>
    public sealed record Call(DateTime Started, string NumberDialled, TimeSpan Duration, string Extension,
        string CallType, string? ForwardedTo, decimal Cost);

    public static void Run()
    {
        Console.WriteLine("=== Call Log Report (20 landscape pages) ===");

        var (pdf, calls) = Create();
        var outputPath = Path.Combine(AppContext.BaseDirectory, "call_log.pdf");
        File.WriteAllBytes(outputPath, pdf);

        Console.WriteLine($"  {calls.Count} calls on {PageCount} pages, {pdf.Length:N0} bytes");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    /// <summary>Creates the report and returns it with the calls it lists.</summary>
    public static (byte[] Pdf, IReadOnlyList<Call> Calls) Create()
    {
        var calls = GenerateCalls(PageCount * RowsPerPage);

        using var doc = new PdfDocument(PageOrientation.Landscape, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Call log, November 2026";
        doc.Subject = "Outgoing calls by extension (fictitious data)";
        doc.SetMargins(12, 12, 12);
        // Each page holds a fixed number of rows, placed below; nothing should flow onto an extra page.
        doc.SetAutoPageBreak(false);

        // A4 landscape is 297 mm wide: 273 mm between the margins, shared by the seven columns.
        TableColumn[] columns =
        [
            new(40, ColumnType.Absolute), // Date & Time
            new(52, ColumnType.Absolute), // Number Dialled
            new(28, ColumnType.Absolute), // Duration
            new(26, ColumnType.Absolute), // From Ext.
            new(34, ColumnType.Absolute), // Call Type
            new(52, ColumnType.Absolute), // Forwarded To
            new(41, ColumnType.Absolute), // Cost
        ];
        string[] headings = ["Date & Time", "Number Dialled", "Duration", "From Ext.", "Call Type", "Forwarded To", "Cost"];

        var header = new CellStyle
        {
            BackgroundColor = PdfColor.RGB(31, 56, 100),
            TextColor = PdfColor.White,
            TextAlignment = TextAlign.Left,
        };
        header.SetPadding(1.5);
        // Every other row is shaded; all rows share the same thin grey borders.
        var plain = RowStyle(shaded: false, TextAlign.Left);
        var shaded = RowStyle(shaded: true, TextAlign.Left);
        var plainRight = RowStyle(shaded: false, TextAlign.Right);
        var shadedRight = RowStyle(shaded: true, TextAlign.Right);

        var engine = new TableLayoutEngine();
        for (int page = 0; page < PageCount; page++)
        {
            doc.AddPage();

            doc.SetFont("Helvetica", FontStyle.Bold, 14);
            doc.SetTextColor(31, 56, 100);
            doc.SetXY(12, 12);
            doc.Cell(0, 8, "Call log, November 2026", newLine: true);
            doc.SetFont("Helvetica", FontStyle.None, 9);
            doc.SetTextColor(90, 90, 90);
            doc.Cell(0, 5, "Outgoing calls by extension. All numbers are fictitious.", newLine: true);
            doc.SetTextColor(0, 0, 0);

            var builder = new TableBuilder()
                .SetColumns(columns)
                .SetTableStyle(new TableStyle { DefaultBorderWidth = 0.2, DefaultFontSize = 9, DefaultFontFamily = "Helvetica" })
                .AddHeaderRow();
            foreach (string heading in headings)
                builder.AddCell(heading, style: header);

            for (int row = 0; row < RowsPerPage; row++)
            {
                var call = calls[page * RowsPerPage + row];
                bool alt = row % 2 == 1;
                var cell = alt ? shaded : plain;
                builder.AddRow()
                    .AddCell(call.Started.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), style: cell)
                    .AddCell(call.NumberDialled, style: cell)
                    .AddCell(call.Duration.ToString(@"hh\:mm\:ss", CultureInfo.InvariantCulture), style: cell)
                    .AddCell(call.Extension, style: cell)
                    .AddCell(call.CallType, style: cell)
                    .AddCell(call.ForwardedTo ?? "", style: cell)
                    .AddCell(call.Cost.ToString("0.00", CultureInfo.InvariantCulture), style: alt ? shadedRight : plainRight);
            }

            doc.SetFont("Helvetica", FontStyle.None, 9);
            engine.Render(doc, builder.Build(), 12, 31, 273);

            doc.SetFont("Helvetica", FontStyle.None, 8);
            doc.SetTextColor(90, 90, 90);
            doc.SetXY(12, 200);
            doc.Cell(100, 5, $"Page {page + 1} of {PageCount}");
        }

        if (doc.Pages.Count != PageCount)
            throw new InvalidOperationException($"Expected {PageCount} pages, got {doc.Pages.Count}.");

        return (doc.ToByteArray(), calls);
    }

    private static CellStyle RowStyle(bool shaded, TextAlign align)
    {
        var style = new CellStyle { TextAlignment = align, BorderColor = PdfColor.RGB(180, 188, 200) };
        if (shaded)
            style.BackgroundColor = PdfColor.RGB(235, 240, 248);
        style.SetBorders(0.2);
        style.SetPadding(1.5);
        return style;
    }

    private static List<Call> GenerateCalls(int count)
    {
        var random = new Random(20261112);
        string[] extensions = ["2001", "2002", "2014", "2107", "2110", "2203", "2215", "2301", "2318", "2402", "2416", "2500"];
        var calls = new List<Call>(count);
        var time = new DateTime(2026, 11, 2, 8, 0, 0);

        for (int i = 0; i < count; i++)
        {
            time = time.AddMinutes(random.Next(1, 22));
            if (time.Hour >= 17)
                time = NextWorkingMorning(time, random);

            var (number, type, ratePerMinute) = RandomNumber(random);
            var duration = TimeSpan.FromSeconds(random.Next(8, 1800));
            string? forwardedTo = random.Next(100) < 15 ? RandomNumber(random).Number : null;
            decimal cost = Math.Round(ratePerMinute * (decimal)Math.Ceiling(duration.TotalMinutes), 2);

            calls.Add(new Call(time, number, duration, extensions[random.Next(extensions.Length)], type, forwardedTo, cost));
        }
        return calls;
    }

    private static DateTime NextWorkingMorning(DateTime time, Random random)
    {
        var day = time.Date.AddDays(1);
        while (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            day = day.AddDays(1);
        return day.AddHours(8).AddMinutes(random.Next(0, 20));
    }

    // Fictitious numbers in several formats. The UK, US and Australian ones are from ranges set aside for drama and
    // examples; the South African ones only look real.
    private static (string Number, string Type, decimal RatePerMinute) RandomNumber(Random random)
    {
        int n = random.Next(100);
        int last4 = random.Next(0, 10000);
        return n switch
        {
            < 35 => ($"021 555 {last4:0000}", "Local", 0.45m),
            < 50 => ($"011 555 {last4:0000}", "National", 0.60m),
            < 75 => ($"0{random.Next(71, 85)} 555 {last4:0000}", "Mobile", 1.10m),
            < 84 => ($"+44 20 7946 0{random.Next(0, 1000):000}", "International", 2.40m),
            < 93 => ($"+1 202-555-01{random.Next(0, 100):00}", "International", 1.90m),
            _ => ($"+61 2 5550 {last4:0000}", "International", 2.80m),
        };
    }
}
