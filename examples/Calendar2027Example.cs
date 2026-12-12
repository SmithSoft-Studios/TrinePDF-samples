// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Globalization;
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// A 2027 wall calendar: twelve landscape pages, one month each, with ISO week numbers, shaded weekends, the days of
/// the months either side, small calendars of the previous and next month, and South African public holidays.
/// The holidays are worked out, not typed in: Good Friday and Family Day follow Easter, and a holiday that falls on
/// a Sunday makes the Monday a public holiday too (Public Holidays Act 36 of 1994, section 2(1)).
/// </summary>
public static class Calendar2027Example
{
    public const int Year = 2027;

    // A4 landscape, in millimetres.
    private const double Left = 12, GridTop = 47, GridBottom = 188, WeekColumn = 9;
    private const double DayWidth = (297 - 2 * Left - WeekColumn) / 7;

    private static readonly string[] DayNames = ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    // One accent colour per month, from winter blue in January round to summer red in December.
    private static readonly (int R, int G, int B)[] Accents =
    [
        (41, 98, 160), (52, 120, 170), (36, 140, 140), (46, 139, 87), (96, 140, 60), (150, 130, 40),
        (190, 110, 40), (200, 80, 50), (170, 60, 90), (120, 70, 150), (80, 80, 160), (180, 40, 60),
    ];

    public static void Run()
    {
        Console.WriteLine("=== Calendar 2027 ===");

        var holidays = SouthAfricanPublicHolidays(Year);

        using var doc = new PdfDocument(PageOrientation.Landscape, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = $"Calendar {Year}";
        doc.Subject = "South African public holidays";
        doc.SetAutoPageBreak(false);

        for (int month = 1; month <= 12; month++)
            MonthPage(doc, month, holidays);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "calendar_2027.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  {holidays.Count} public holidays in {Year}:");
        foreach (var (date, name) in holidays)
            Console.WriteLine($"    {date.ToString("ddd d MMM", CultureInfo.InvariantCulture)}  {name}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    /// <summary>The public holidays of a year in South Africa, in date order.</summary>
    public static SortedDictionary<DateOnly, string> SouthAfricanPublicHolidays(int year)
    {
        var days = new SortedDictionary<DateOnly, string>
        {
            [new(year, 1, 1)] = "New Year's Day",
            [new(year, 3, 21)] = "Human Rights Day",
            [new(year, 4, 27)] = "Freedom Day",
            [new(year, 5, 1)] = "Workers' Day",
            [new(year, 6, 16)] = "Youth Day",
            [new(year, 8, 9)] = "National Women's Day",
            [new(year, 9, 24)] = "Heritage Day",
            [new(year, 12, 16)] = "Day of Reconciliation",
            [new(year, 12, 25)] = "Christmas Day",
            [new(year, 12, 26)] = "Day of Goodwill",
        };
        var easter = EasterSunday(year);
        days[easter.AddDays(-2)] = "Good Friday";
        days[easter.AddDays(1)] = "Family Day";

        // A holiday on a Sunday makes the following Monday a public holiday. If that Monday is already one (as when
        // Christmas falls on a Saturday and the Day of Goodwill on the Sunday), the next free day is used.
        foreach (var (date, name) in days.Where(d => d.Key.DayOfWeek == DayOfWeek.Sunday).ToList())
        {
            var observed = date.AddDays(1);
            while (days.ContainsKey(observed))
                observed = observed.AddDays(1);
            days[observed] = $"Public holiday ({name})";
        }
        return days;
    }

    // Easter Sunday in the Gregorian calendar (the anonymous "Meeus/Jones/Butcher" computus).
    private static DateOnly EasterSunday(int year)
    {
        int a = year % 19, b = year / 100, c = year % 100, d = b / 4, e = b % 4;
        int f = (b + 8) / 25, g = (b - f + 1) / 3, h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4, k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7, m = (a + 11 * h + 22 * l) / 451;
        int month = (h + l - 7 * m + 114) / 31, day = (h + l - 7 * m + 114) % 31 + 1;
        return new DateOnly(year, month, day);
    }

    private static void MonthPage(PdfDocument doc, int month, SortedDictionary<DateOnly, string> holidays)
    {
        doc.AddPage();
        var (ar, ag, ab) = Accents[month - 1];
        var first = new DateOnly(Year, month, 1);

        // Header band: the month name, the year, and the months either side.
        doc.LinearGradient(0, 0, 297, 38, [new GradientStop(0, ar, ag, ab), new GradientStop(1, Mix(ar, 30), Mix(ag, 30), Mix(ab, 30))], angleDegrees: 0);
        doc.SetFont("Helvetica", FontStyle.Bold, 40);
        doc.SetTextColor(255, 255, 255);
        doc.SetXY(Left, 7);
        doc.Cell(150, 16, first.ToString("MMMM", CultureInfo.InvariantCulture));
        doc.SetFont("Helvetica", FontStyle.None, 15);
        doc.SetTextColor(235, 240, 250);
        doc.SetXY(Left + 1, 24);
        doc.Cell(60, 7, Year.ToString(CultureInfo.InvariantCulture));
        MiniMonth(doc, 196, 6, first.AddMonths(-1));
        MiniMonth(doc, 243, 6, first.AddMonths(1));

        // Day names over the grid.
        doc.SetFont("Helvetica", FontStyle.Bold, 9);
        for (int d = 0; d < 7; d++)
        {
            if (d >= 5) doc.SetTextColor(ar, ag, ab); else doc.SetTextColor(60, 60, 70);
            doc.SetXY(Left + WeekColumn + d * DayWidth + 2, GridTop - 6);
            doc.Cell(DayWidth - 4, 5, DayNames[d].ToUpperInvariant());
        }

        // The grid starts on the Monday on or before the 1st and runs to the Sunday on or after the last day.
        var start = first.AddDays(-(((int)first.DayOfWeek + 6) % 7));
        var last = first.AddMonths(1).AddDays(-1);
        int weeks = (last.DayNumber - start.DayNumber) / 7 + 1;
        double rowHeight = (GridBottom - GridTop) / weeks;

        for (int w = 0; w < weeks; w++)
        {
            double y = GridTop + w * rowHeight;
            var monday = start.AddDays(w * 7);

            doc.SetFont("Helvetica", FontStyle.None, 7);
            doc.SetTextColor(150, 150, 160);
            doc.SetXY(Left, y + 2);
            doc.Cell(WeekColumn - 1, 4, $"W{ISOWeek.GetWeekOfYear(monday.ToDateTime(TimeOnly.MinValue))}", align: TextAlign.Center);

            for (int d = 0; d < 7; d++)
            {
                var date = monday.AddDays(d);
                double x = Left + WeekColumn + d * DayWidth;
                bool inMonth = date.Month == month;
                bool weekend = d >= 5;
                holidays.TryGetValue(date, out string? holiday);

                if (holiday is not null && inMonth)
                    doc.SetFillColor(Mix(ar, 86), Mix(ag, 86), Mix(ab, 86));
                else if (weekend)
                    doc.SetFillColor(246, 244, 240);
                else
                    doc.SetFillColor(255, 255, 255);
                doc.SetDrawColor(215, 215, 222);
                doc.SetLineWidth(0.2);
                doc.Rect(x, y, DayWidth, rowHeight, DrawStyle.StrokeAndFill);

                doc.SetFont("Helvetica", FontStyle.Bold, inMonth ? 14 : 10);
                if (!inMonth) doc.SetTextColor(200, 200, 206);
                else if (weekend || holiday is not null) doc.SetTextColor(ar, ag, ab);
                else doc.SetTextColor(40, 40, 48);
                doc.SetXY(x + 1.5, y + 1.5);
                doc.Cell(14, 6, date.Day.ToString(CultureInfo.InvariantCulture));

                if (holiday is not null && inMonth)
                {
                    doc.SetFont("Helvetica", FontStyle.Bold, 7);
                    doc.SetTextColor(Mix(ar, -35), Mix(ag, -35), Mix(ab, -35));
                    doc.SetXY(x + 1.5, y + rowHeight - 9);
                    doc.MultiCell(DayWidth - 3, 3.3, holiday);
                }
            }
        }

        // Key and source, kept clear of the bottom edge.
        doc.SetFillColor(Mix(ar, 86), Mix(ag, 86), Mix(ab, 86));
        doc.SetDrawColor(215, 215, 222);
        doc.Rect(Left, 191.5, 4, 3, DrawStyle.StrokeAndFill);
        doc.SetFillColor(246, 244, 240);
        doc.Rect(Left + 34, 191.5, 4, 3, DrawStyle.StrokeAndFill);
        doc.SetFont("Helvetica", FontStyle.None, 7);
        doc.SetTextColor(110, 110, 120);
        doc.SetXY(Left + 5.5, 191);
        doc.Cell(28, 4, "Public holiday");
        doc.SetXY(Left + 39.5, 191);
        doc.Cell(20, 4, "Weekend");
        doc.SetXY(Left + 62, 191);
        doc.Cell(170, 4, "South African public holidays. A holiday on a Sunday makes the Monday a public holiday too.");
    }

    // A small calendar of one month, in white on the header band.
    private static void MiniMonth(PdfDocument doc, double x, double y, DateOnly first)
    {
        const double cell = 6;
        doc.SetFont("Helvetica", FontStyle.Bold, 7.5);
        doc.SetTextColor(255, 255, 255);
        doc.SetXY(x, y);
        doc.Cell(cell * 7, 4, first.ToString("MMMM yyyy", CultureInfo.InvariantCulture));
        doc.SetFont("Helvetica", FontStyle.None, 5.5);
        doc.SetTextColor(220, 230, 245);
        for (int d = 0; d < 7; d++)
        {
            doc.SetXY(x + d * cell, y + 4.5);
            doc.Cell(cell, 3, "MTWTFSS"[d].ToString(), align: TextAlign.Center);
        }
        doc.SetTextColor(255, 255, 255);
        int offset = ((int)first.DayOfWeek + 6) % 7;
        int days = DateTime.DaysInMonth(first.Year, first.Month);
        for (int day = 1; day <= days; day++)
        {
            int index = offset + day - 1;
            doc.SetXY(x + index % 7 * cell, y + 8 + index / 7 * 3.6);
            doc.Cell(cell, 3.4, day.ToString(CultureInfo.InvariantCulture), align: TextAlign.Center);
        }
    }

    // Moves a colour component towards white (percent > 0) or black (percent < 0).
    private static int Mix(int component, int percent) => percent >= 0
        ? component + (255 - component) * percent / 100
        : component * (100 + percent) / 100;
}
