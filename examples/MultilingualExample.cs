// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Fonts;

namespace TrinePDF.Examples;

/// <summary>
/// "Hello, world" in twenty languages and twelve scripts, using fonts installed on this machine. For each line
/// the example tries a list of well-known families from Windows, macOS and Linux and keeps the first one that
/// has a glyph for every character, which it checks with <see cref="PdfDocument.FontWarnings"/> in a scratch
/// document. Lines with no suitable font are left out and listed. Arabic and Hebrew are written right to left with
/// <see cref="PdfDocument.SetTextDirection"/>, which shapes them so Arabic letters join.
/// </summary>
/// <remarks>
/// Scripts that need shaping when written left to right, such as Devanagari, Bengali, Tamil and Thai, are not
/// included: TrinePDF shapes text only in right-to-left mode, so their vowel signs and conjuncts would come out
/// wrongly.
/// </remarks>
public static class MultilingualExample
{
    private sealed record Line(string Language, string Script, string Text, bool RightToLeft, string[] Fonts);

    private static readonly string[] Latin = ["Segoe UI", "Arial", "Helvetica Neue", "DejaVu Sans", "Noto Sans", "Liberation Sans"];

    // Some CJK fonts are listed by the scanner under their local name (for example 微软雅黑 for Microsoft YaHei), so
    // the local names are tried as well as the English ones.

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
            ["Microsoft YaHei", "Microsoft YaHei UI", "微软雅黑", "PingFang SC", "Noto Sans CJK SC", "Noto Sans SC"]),
        new("Japanese", "Kana and kanji", "こんにちは、世界", false,
            ["Yu Gothic", "Yu Gothic UI", "游ゴシック", "Meiryo", "Hiragino Sans", "Noto Sans CJK JP", "Noto Sans JP"]),
        new("Korean", "Hangul", "안녕하세요, 세계", false,
            ["Malgun Gothic", "맑은 고딕", "Apple SD Gothic Neo", "Noto Sans CJK KR", "Noto Sans KR", "NanumGothic"]),
        new("Cherokee", "Cherokee", "ᎣᏏᏲ, ᎡᎶᎯ", false,
            ["Gadugi", "Plantagenet Cherokee", "Noto Sans Cherokee"]),
    ];

    public static void Run()
    {
        Console.WriteLine("=== Hello, World in Many Scripts ===");

        var regular = RegularFaces();

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Hello, world in many scripts";
        doc.SetAutoPageBreak(false);
        doc.AddPage();

        // A coloured band with the title.
        doc.LinearGradient(0, 0, 210, 34, [new GradientStop(0, 24, 45, 84), new GradientStop(1, 41, 128, 185)], angleDegrees: 0);
        doc.SetFont("Helvetica", FontStyle.Bold, 26);
        doc.SetTextColor(255, 255, 255);
        doc.SetXY(16, 9);
        doc.Cell(0, 10, "Hello, world");
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(210, 225, 245);
        doc.SetXY(16, 21);
        doc.Cell(0, 5, "In twenty languages, with fonts found on this machine.");

        var used = new Dictionary<string, string>();   // family added to the document -> its file
        var skipped = new List<string>();
        double y = 42;
        int row = 0;
        foreach (var line in Lines)
        {
            var entry = FindFont(regular, line);
            if (entry is null)
            {
                skipped.Add($"{line.Language} ({line.Script})");
                continue;
            }
            if (!used.ContainsKey(entry.FamilyName))
            {
                doc.AddFont(entry);
                used[entry.FamilyName] = Path.GetFileName(entry.FilePath);
            }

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
            doc.Cell(40, 3.5, $"{line.Script} · {Path.GetFileName(entry.FilePath)}");

            doc.SetFont(entry.FamilyName, FontStyle.None, 17);
            doc.SetTextColor(30, 30, 36);
            doc.SetTextDirection(line.RightToLeft ? TextDirection.RightToLeft : TextDirection.LeftToRight);
            doc.SetXY(60, y);
            doc.Cell(132, 9, line.Text);   // right-to-left lines align to the right edge of the cell
            doc.SetTextDirection(TextDirection.LeftToRight);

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

        Console.WriteLine($"  {row} of {Lines.Length} lines drawn, with {used.Count} fonts:");
        foreach (var (family, file) in used)
            Console.WriteLine($"    {family} ({file})");
        if (skipped.Count > 0)
            Console.WriteLine($"  Skipped, no installed font covers them: {string.Join(", ", skipped)}");
        foreach (string warning in doc.FontWarnings)
            Console.WriteLine($"  Font warning: {warning}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    // The first candidate family that is installed, may be embedded and has a glyph for every character of the
    // line. A scratch document draws the line; FontWarnings lists any character the font could not write.
    private static FontRegistryEntry? FindFont(Dictionary<string, FontRegistryEntry> regular, Line line)
    {
        foreach (string family in line.Fonts)
        {
            if (!regular.TryGetValue(family, out var entry))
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

    // The regular face of each installed family. The scanner reports only bold and italic, so a family's light,
    // semibold and black faces are all listed as plain (FontStyle.None) too; of those, the face with the shortest
    // file name is nearly always the regular one (segoeui.ttf rather than seguisb.ttf or segoeuil.ttf).
    private static Dictionary<string, FontRegistryEntry> RegularFaces()
    {
        var scanner = new SystemFontScanner();
        return SystemFontScanner.GetSystemFontDirectories()
            .Where(Directory.Exists)
            .SelectMany(dir => scanner.ScanDirectory(dir, FontSource.System))
            .Where(e => e.Style == FontStyle.None)
            .GroupBy(e => e.FamilyName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.OrderBy(e => Path.GetFileName(e.FilePath).Length)
                    .ThenBy(e => IsNamedRegular(e) ? 0 : 1).ThenBy(e => e.FaceIndex).First(),
                StringComparer.OrdinalIgnoreCase);
    }

    // YuGothR.ttc, Arial-Regular.ttf: names that say "regular" win a tie with YuGothL.ttc or YuGothM.ttc.
    private static bool IsNamedRegular(FontRegistryEntry entry)
    {
        string stem = Path.GetFileNameWithoutExtension(entry.FilePath);
        return stem.EndsWith("Regular", StringComparison.OrdinalIgnoreCase) || stem.EndsWith('R');
    }
}
