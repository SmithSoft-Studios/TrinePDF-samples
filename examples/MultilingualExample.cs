// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Fonts;

namespace TrinePDF.Examples;

/// <summary>
/// "Hello, world" in more than thirty languages and twenty scripts, using fonts installed on this machine. Page 1
/// has alphabets, right-to-left scripts and CJK; page 2 has scripts that are shaped from left to right, where
/// letters combine into conjuncts, vowel signs move before or around their consonant and marks stack. For each line
/// the example tries a list of well-known families from Windows, macOS and Linux and keeps the first one that has a
/// glyph for every character, which it checks with <see cref="PdfDocument.FontWarnings"/> in a scratch document.
/// Lines with no suitable font are left out and listed. Text in an embedded font is shaped in both directions;
/// Arabic and Hebrew are written right to left with <see cref="PdfDocument.SetTextDirection"/>.
/// </summary>
public static class MultilingualExample
{
    private sealed record Line(string Language, string Script, string Text, bool RightToLeft, string[] Fonts, bool Shaped = false);

    private static readonly string[] Latin = ["Segoe UI", "Arial", "Helvetica Neue", "DejaVu Sans", "Noto Sans", "Liberation Sans"];

    private static readonly string[] Indic = ["Nirmala UI", "Noto Sans"];
    private static readonly string[] SouthEastAsian = ["Leelawadee UI", "Leelawadee"];

    private static readonly Line[] Lines =
    [
        new("English", "Latin", "Hello, world", false, Latin),
        new("Afrikaans", "Latin", "Hallo, wêreld", false, Latin),
        new("isiZulu", "Latin", "Sawubona, mhlaba", false, Latin),
        new("Sesotho", "Latin", "Lumela, lefatše", false, Latin),
        new("French", "Latin", "Bonjour le monde", false, Latin),
        new("Polish", "Latin", "Witaj, świecie", false, Latin),
        new("Turkish", "Latin", "Merhaba dünya", false, Latin),
        new("Vietnamese", "Latin", "Xin chào thế giới", false, Latin),
        new("Greek", "Greek", "Γεια σου, κόσμε", false, Latin),
        new("Russian", "Cyrillic", "Привет, мир", false, Latin),
        new("Ukrainian", "Cyrillic", "Привіт, світе", false, Latin),
        new("Armenian", "Armenian", "Բարեւ աշխարհ", false,
            ["Segoe UI", "Sylfaen", "Noto Sans Armenian", "DejaVu Sans", "Mshtakan"]),
        new("Georgian", "Georgian", "გამარჯობა, მსოფლიო", false,
            ["Segoe UI", "Sylfaen", "Noto Sans Georgian", "DejaVu Sans"]),
        new("Amharic", "Ethiopic", "ሰላም ዓለም", false,
            ["Ebrima", "Nyala", "Noto Sans Ethiopic", "Kefa", "Abyssinica SIL"]),
        new("Arabic", "Arabic", "مرحبا بالعالم", true,
            ["Segoe UI", "Arial", "Noto Naskh Arabic", "Noto Sans Arabic", "DejaVu Sans", "Geeza Pro"]),
        new("Hebrew", "Hebrew", "שלום עולם", true,
            ["Segoe UI", "Arial", "Noto Sans Hebrew", "DejaVu Sans", "Arial Hebrew"]),
        new("Chinese", "Han", "你好，世界", false,
            ["Microsoft YaHei", "Microsoft YaHei UI", "PingFang SC", "Noto Sans CJK SC", "Noto Sans SC"]),
        new("Japanese", "Kana and kanji", "こんにちは、世界", false,
            ["Yu Gothic", "Yu Gothic UI", "Meiryo", "Hiragino Sans", "Noto Sans CJK JP", "Noto Sans JP"]),
        new("Korean", "Hangul", "안녕하세요, 세계", false,
            ["Malgun Gothic", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Noto Sans KR", "NanumGothic"]),
        new("Cherokee", "Cherokee", "ᎣᏏᏲ, ᎡᎶᎯ", false,
            ["Gadugi", "Plantagenet Cherokee", "Noto Sans Cherokee"]),

        // Shaped from left to right: conjuncts, reordered vowel signs and stacked marks.
        new("Hindi", "Devanagari", "नमस्ते दुनिया", false,
            [.. Indic, "Mangal", "Kohinoor Devanagari", "Noto Sans Devanagari", "Lohit Devanagari"], true),
        new("Bengali", "Bengali", "হ্যালো বিশ্ব", false,
            [.. Indic, "Vrinda", "Kohinoor Bangla", "Noto Sans Bengali", "Lohit Bengali"], true),
        new("Gujarati", "Gujarati", "નમસ્તે દુનિયા", false,
            [.. Indic, "Shruti", "Kohinoor Gujarati", "Noto Sans Gujarati", "Lohit Gujarati"], true),
        new("Punjabi", "Gurmukhi", "ਸਤ ਸ੍ਰੀ ਅਕਾਲ ਦੁਨੀਆ", false,
            [.. Indic, "Raavi", "Gurmukhi MN", "Noto Sans Gurmukhi", "Lohit Gurmukhi"], true),
        new("Tamil", "Tamil", "வணக்கம் உலகம்", false,
            [.. Indic, "Latha", "Tamil Sangam MN", "Noto Sans Tamil", "Lohit Tamil"], true),
        new("Telugu", "Telugu", "హలో ప్రపంచం", false,
            [.. Indic, "Gautami", "Telugu Sangam MN", "Noto Sans Telugu", "Lohit Telugu"], true),
        new("Kannada", "Kannada", "ನಮಸ್ಕಾರ ಜಗತ್ತು", false,
            [.. Indic, "Tunga", "Kannada Sangam MN", "Noto Sans Kannada", "Lohit Kannada"], true),
        new("Malayalam", "Malayalam", "ഹലോ ലോകം", false,
            [.. Indic, "Kartika", "Malayalam Sangam MN", "Noto Sans Malayalam", "Lohit Malayalam"], true),
        new("Sinhala", "Sinhala", "ආයුබෝවන් ලෝකය", false,
            [.. Indic, "Iskoola Pota", "Sinhala Sangam MN", "Noto Sans Sinhala"], true),
        new("Thai", "Thai", "สวัสดีชาวโลกทั้งหลาย", false,
            [.. SouthEastAsian, "Tahoma", "Thonburi", "Noto Sans Thai"], true),
        new("Lao", "Lao", "ສະບາຍດີ ຊາວໂລກ", false,
            [.. SouthEastAsian, "Lao UI", "Lao Sangam MN", "Noto Sans Lao"], true),
        new("Khmer", "Khmer", "សួស្តីពិភពលោក", false,
            [.. SouthEastAsian, "Khmer UI", "Khmer Sangam MN", "Noto Sans Khmer"], true),
        new("Burmese", "Myanmar", "မင်္ဂလာပါ ကမ္ဘာလောက", false,
            ["Myanmar Text", "Myanmar Sangam MN", "Noto Sans Myanmar", "Padauk"], true),
    ];

    public static void Run()
    {
        Console.WriteLine("=== Hello, World in Many Scripts ===");

        var fonts = InstalledFonts();

        // Find a font for every line first, so the title can say how many are shown.
        var shown = new List<(Line Line, FontRegistryEntry Font)>();
        var skipped = new List<string>();
        foreach (var line in Lines)
        {
            if (FindFont(fonts, line) is { } font)
                shown.Add((line, font));
            else
                skipped.Add($"{line.Language} ({line.Script})");
        }
        int scripts = shown.Select(s => s.Line.Script).Distinct().Count();

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Hello, world in many scripts";
        doc.SetAutoPageBreak(false);

        var used = new Dictionary<string, string>();   // family added to the document -> its file
        Band(doc, "Hello, world", $"In {shown.Count} languages and {scripts} scripts, with fonts found on this machine.");
        double y = 42;
        int row = 0;
        bool shapedPage = false;
        foreach (var (line, font) in shown)
        {
            if (line.Shaped && !shapedPage)
            {
                shapedPage = true;
                Band(doc, "Shaped from left to right",
                    "Letters join into conjuncts, vowel signs move around their consonant and marks stack above and below.");
                y = 42;
                row = 0;
            }
            if (!used.ContainsKey(font.FamilyName))
            {
                doc.AddFont(font);
                used[font.FamilyName] = Path.GetFileName(font.FilePath);
            }
            DrawLine(doc, line, font, y, row);
            y += 11;
            row++;
        }

        if (skipped.Count > 0)
        {
            doc.SetFont("Helvetica", FontStyle.Italic, 8);
            doc.SetTextColor(130, 130, 140);
            doc.SetXY(16, y + 3);
            doc.MultiCell(150, 4, "Not shown, because no installed font covers them: " + string.Join(", ", skipped) + ".");
        }

        var outputPath = Path.Combine(AppContext.BaseDirectory, "multilingual.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  {shown.Count} of {Lines.Length} lines drawn in {scripts} scripts, on {doc.Pages.Count} pages, with {used.Count} fonts:");
        foreach (var (family, file) in used)
            Console.WriteLine($"    {family} ({file})");
        if (skipped.Count > 0)
            Console.WriteLine($"  Skipped, no installed font covers them: {string.Join(", ", skipped)}");
        foreach (string warning in doc.FontWarnings)
            Console.WriteLine($"  Font warning: {warning}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    // A coloured band across the top of a new page, with a title and one line under it.
    private static void Band(PdfDocument doc, string title, string subtitle)
    {
        doc.AddPage();
        doc.LinearGradient(0, 0, 210, 34, [new GradientStop(0, 24, 45, 84), new GradientStop(1, 41, 128, 185)], angleDegrees: 0);
        doc.SetFont("Helvetica", FontStyle.Bold, 26);
        doc.SetTextColor(255, 255, 255);
        doc.SetXY(16, 9);
        doc.Cell(0, 10, title);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(210, 225, 245);
        doc.SetXY(16, 21);
        doc.Cell(0, 5, subtitle);
    }

    // One row: the language and script on the left, the greeting in its own font on the right.
    private static void DrawLine(PdfDocument doc, Line line, FontRegistryEntry font, double y, int row)
    {
        if (row % 2 == 0)
        {
            doc.SetFillColor(244, 247, 252);
            doc.Rect(12, y - 1, 186, 11, DrawStyle.Fill);
        }

        doc.SetFont("Helvetica", FontStyle.Bold, 9);
        doc.SetTextColor(24, 45, 84);
        doc.SetXY(16, y + 1);
        doc.Cell(34, 4, line.Language);
        doc.SetFont("Helvetica", FontStyle.None, 7);
        doc.SetTextColor(130, 130, 140);
        doc.SetXY(16, y + 5);
        doc.Cell(40, 3.5, $"{line.Script} · {Path.GetFileName(font.FilePath)}");

        doc.SetFont(font.FamilyName, FontStyle.None, 17);
        doc.SetTextColor(30, 30, 36);
        doc.SetTextDirection(line.RightToLeft ? TextDirection.RightToLeft : TextDirection.LeftToRight);
        doc.SetXY(60, y);
        doc.Cell(132, 9, line.Text);   // right-to-left lines align to the right edge of the cell
        doc.SetTextDirection(TextDirection.LeftToRight);
    }

    // The first candidate family that is installed, may be embedded and has a glyph for every character of the
    // line. A scratch document draws the line; FontWarnings lists any character the font could not write.
    private static FontRegistryEntry? FindFont(FontRegistry fonts, Line line)
    {
        foreach (string family in line.Fonts)
        {
            if (!fonts.TryLookup(family, FontStyle.None, out var entry) || entry is null)
                continue;
            try
            {
                using var probe = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
                probe.AddFont(entry);
                probe.AddPage();
                probe.SetFont(entry.FamilyName, FontStyle.None, 12);
                probe.SetTextDirection(line.RightToLeft ? TextDirection.RightToLeft : TextDirection.LeftToRight);
                probe.Cell(0, 8, line.Text);
                if (probe.FontWarnings.Count == 0)
                    return entry;
            }
            catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException or NotSupportedException
                                           or ArgumentOutOfRangeException)
            {
                // Embedding not allowed, or a file that cannot be used: try the next family.
            }
        }
        return null;
    }

    // Every font installed on this machine. The registry picks a family's regular face by its weight, so "Segoe UI"
    // is segoeui.ttf rather than its Semibold or Light face, and finds a family by its English or its local name.
    private static FontRegistry InstalledFonts()
    {
        var registry = new FontRegistry();
        var scanner = new SystemFontScanner();
        foreach (string dir in SystemFontScanner.GetSystemFontDirectories().Where(Directory.Exists))
        {
            foreach (var entry in scanner.ScanDirectory(dir, FontSource.System))
                registry.Register(entry);
        }
        return registry;
    }
}
