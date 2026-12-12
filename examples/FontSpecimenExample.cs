// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Globalization;
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Fonts;

namespace TrinePDF.Examples;

/// <summary>
/// A type specimen. Page 1 shows the twelve standard PDF text fonts, which every PDF reader has and which need no
/// font file. Page 2 shows the other two standard fonts, Symbol and ZapfDingbats, written with ordinary Unicode
/// text. Page 3 shows sizes, letter spacing, horizontal scaling, outline text and colour. Page 4 shows a few fonts
/// found on this machine, embedded (only the characters used) with
/// <see cref="PdfDocument.AddFont(FontRegistryEntry)"/>.
/// </summary>
public static class FontSpecimenExample
{
    private static readonly PdfColor Navy = PdfColor.RGB(24, 45, 84);
    private static readonly PdfColor Grey = PdfColor.RGB(120, 120, 128);
    private const string Pangram = "Sphinx of black quartz, judge my vow.";

    public static void Run()
    {
        Console.WriteLine("=== Font Specimen ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Type specimen";
        doc.SetMargins(18, 16, 18);
        doc.SetAutoPageBreak(false);

        StandardFonts(doc);
        SymbolFonts(doc);
        SizeAndSpacing(doc);
        int installed = InstalledFonts(doc);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "font_specimen.pdf");
        doc.Save(outputPath);
        foreach (string warning in doc.FontWarnings)
            Console.WriteLine($"  Font warning: {warning}");
        Console.WriteLine($"  {installed} installed fonts shown on page 4");
        Console.WriteLine($"  Saved to: {outputPath}");
    }

    private static void StandardFonts(PdfDocument doc)
    {
        doc.AddPage();

        // A large "Aa" beside the title.
        doc.SetFont("Times-Roman", FontStyle.Bold | FontStyle.Italic, 96);
        doc.SetTextColor(166, 124, 46);
        doc.SetXY(14, 14);
        doc.Cell(60, 36, "Aa");
        doc.SetFont("Helvetica", FontStyle.Bold, 28);
        doc.SetTextColor(Navy);
        doc.SetXY(78, 20);
        doc.Cell(0, 12, "Type specimen", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(Grey);
        doc.SetXY(78, 34);
        doc.MultiCell(114, 5, "The standard PDF text fonts: three families in four styles. Every PDF reader has them, so they need no font file and add nothing to the size of the document.");

        double y = 58;
        y = Family(doc, y, "Helvetica", "Sans serif");
        y = Family(doc, y, "Times-Roman", "Serif");
        y = Family(doc, y, "Courier", "Monospaced");

        doc.SetFont("Helvetica", FontStyle.Italic, 8.5);
        doc.SetTextColor(Grey);
        doc.SetXY(18, y + 2);
        doc.Cell(0, 5, "The other two standard fonts, Symbol and ZapfDingbats, hold symbols rather than letters: see page 2.");
    }

    // Symbol and ZapfDingbats take ordinary Unicode text: TrinePDF writes each character as the font's own code, and
    // text extraction gives the Unicode characters back. A character the font does not have is listed in
    // FontWarnings.
    private static void SymbolFonts(PdfDocument doc)
    {
        doc.AddPage();
        Heading(doc, 16, "Symbol and ZapfDingbats");
        doc.SetFont("Helvetica", FontStyle.None, 9.5);
        doc.SetTextColor(Grey);
        doc.SetXY(18, 27);
        doc.MultiCell(174, 4.8, "The other two standard fonts hold symbols rather than letters. Like the text fonts they are in every PDF reader and need no font file. Write them with ordinary Unicode characters: Greek letters, maths operators, check marks.");

        double y = 44;
        y = SymbolSection(doc, y, "Symbol", "Greek and mathematics", 17,
        [
            ("UPPER CASE", "ΑΒΓΔΕΖΗΘΙΚΛΜΝΞΟΠΡΣΤΥΦΧΨΩ"),
            ("LOWER CASE", "αβγδεζηθικλμνξοπρστυφχψω"),
            ("OPERATORS", "± × ÷ ≈ ≠ ≡ ≤ ≥ ∝ ∞ ∂ ∇ √ ∑ ∏ ∫"),
            ("LOGIC, SETS", "∀ ∃ ∈ ∉ ∩ ∪ ⊂ ⊃ ⊆ ⊇ ∅ ∧ ∨ ¬ ⇒ ⇔"),
        ]);

        y = SymbolSection(doc, y + 4, "ZapfDingbats", "Dingbats and ornaments", 19,
        [
            ("CHECK MARKS", "✓ ✔ ✗ ✘   ❏ ❐ ❑ ❒"),
            ("STARS", "✦ ✧ ★ ✩ ✪ ✫ ✬ ✭ ✮ ✯ ✰ ✱ ✲ ✳ ✴ ✵"),
            ("ARROWS", "➔ ➘ ➙ ➚ ➛ ➜ ➝ ➞ ➟ ➠ ➡ ➢ ➣ ➤ ➥ ➦"),
            ("CIRCLED", "① ② ③ ④ ⑤ ❶ ❷ ❸ ❹ ❺ ➀ ➁ ➂ ➊ ➋ ➌"),
            ("OBJECTS", "✁ ✂ ✃ ✄ ☎ ✆ ✈ ✉ ☛ ☞ ✌ ✍ ✎ ✏ ✐ ✑"),
            ("ORNAMENTS", "❀ ❁ ❂ ❃ ❄ ❅ ❆ ❇ ❈ ❉ ❊ ❋ ❦ ❧ ♣ ♦ ♥ ♠"),
        ]);

        // A row of large ornaments in gold, to close the page.
        doc.SetFont("ZapfDingbats", FontStyle.None, 30);
        doc.SetTextColor(166, 124, 46);
        doc.SetXY(18, y + 6);
        doc.Cell(174, 14, "❦   ✿   ❀   ✾   ❁   ✽   ❧", align: TextAlign.Center);
    }

    // A section for one symbol font: its name in Helvetica, then labelled rows drawn in the font itself.
    private static double SymbolSection(PdfDocument doc, double y, string family, string kind, double size,
        (string Label, string Text)[] rows)
    {
        Rule(doc, y);
        doc.SetFont("Helvetica", FontStyle.None, 24);
        doc.SetTextColor(Navy);
        doc.SetXY(18, y + 3);
        doc.Cell(100, 11, family);
        Label(doc, 130, y + 6, kind.ToUpperInvariant(), width: 62, align: TextAlign.Right);
        y += 17;

        foreach (var (label, text) in rows)
        {
            Label(doc, 18, y + 2, label);
            doc.SetFont(family, FontStyle.None, size);
            doc.SetTextColor(30, 30, 36);
            doc.SetXY(48, y - 0.5);
            doc.Cell(0, 8, text);
            y += 10.5;
        }
        return y;
    }

    // A family name in its own regular face, then its four styles and its character set.
    private static double Family(PdfDocument doc, double y, string family, string kind)
    {
        Rule(doc, y);
        doc.SetFont(family, FontStyle.None, 24);
        doc.SetTextColor(Navy);
        doc.SetXY(18, y + 3);
        doc.Cell(100, 11, family);
        Label(doc, 150, y + 6, kind.ToUpperInvariant(), width: 42, align: TextAlign.Right);
        y += 16;

        foreach (var (style, name) in new[] { (FontStyle.None, "Regular"), (FontStyle.Bold, "Bold"),
                     (FontStyle.Italic, "Italic"), (FontStyle.Bold | FontStyle.Italic, "Bold Italic") })
        {
            Label(doc, 18, y + 1, name.ToUpperInvariant());
            doc.SetFont(family, style, 13);
            doc.SetTextColor(30, 30, 36);
            doc.SetXY(48, y - 0.5);
            doc.Cell(0, 6, Pangram);
            y += 7.5;
        }

        doc.SetFont(family, FontStyle.None, family == "Courier" ? 8.5 : 9.5);
        doc.SetTextColor(Grey);
        doc.SetXY(48, y + 0.5);
        doc.Cell(0, 5, "ABCDEFGHIJKLMNOPQRSTUVWXYZ abcdefghijklmnopqrstuvwxyz 0123456789 &@?!%€£©");
        return y + 10;
    }

    private static void SizeAndSpacing(PdfDocument doc)
    {
        doc.AddPage();
        Heading(doc, 16, "Size");

        // A size waterfall: the same word from 8 to 60 points.
        double y = 28;
        foreach (double size in new double[] { 8, 10, 12, 16, 24, 36, 54 })
        {
            double height = size * 0.42;
            Label(doc, 18, y + height / 2 - 2, $"{size} PT");
            doc.SetFont("Times-Roman", FontStyle.None, size);
            doc.SetTextColor(30, 30, 36);
            doc.SetXY(36, y);
            doc.Cell(0, height, "Typography");
            y += height + 2.5;
        }

        y += 4;
        Heading(doc, y, "Letter spacing");
        y += 11;
        foreach (double spacing in new[] { -0.3, 0, 0.8, 2 })
        {
            Label(doc, 18, y + 1.5, spacing == 0 ? "NORMAL" : spacing.ToString("+0.0;-0.0", CultureInfo.InvariantCulture) + " MM");
            doc.SetFont("Helvetica", FontStyle.Bold, 15);
            doc.SetTextColor(Navy);
            doc.SetCharacterSpacing(spacing);
            doc.SetXY(48, y);
            doc.Cell(0, 7, "LETTER SPACING");
            doc.SetCharacterSpacing(0);
            y += 9;
        }

        y += 4;
        Heading(doc, y, "Horizontal scale");
        y += 11;
        foreach (double percent in new double[] { 60, 80, 100, 130 })
        {
            Label(doc, 18, y + 1.5, $"{percent}%");
            doc.SetFont("Helvetica", FontStyle.None, 15);
            doc.SetTextColor(30, 30, 36);
            doc.SetHorizontalScale(percent);
            doc.SetXY(48, y);
            doc.Cell(0, 7, "Condensed and expanded");
            doc.SetHorizontalScale(100);
            y += 9;
        }

        // Fill, outline, and both: the same word in three text render modes.
        y += 4;
        Heading(doc, y, "Fill and outline");
        y += 12;
        doc.SetFont("Helvetica", FontStyle.Bold, 40);
        doc.SetLineWidth(0.35);
        doc.SetDrawColor(24, 45, 84);
        var modes = new[] { (TextRenderMode.Fill, "Fill"), (TextRenderMode.Stroke, "Line"), (TextRenderMode.FillAndStroke, "Both") };
        for (int i = 0; i < modes.Length; i++)
        {
            doc.SetTextRenderMode(modes[i].Item1);
            if (i == 2) doc.SetTextColor(236, 208, 128); else doc.SetTextColor(Navy);
            doc.SetXY(18 + i * 58, y);
            doc.Cell(56, 16, modes[i].Item2);
        }
        doc.SetTextRenderMode(TextRenderMode.Fill);

        // Colour: one word per colour, in a row.
        y += 26;
        Heading(doc, y, "Colour");
        y += 11;
        (int, int, int)[] palette = [(214, 69, 65), (230, 126, 34), (241, 196, 15), (39, 174, 96), (22, 160, 133), (41, 128, 185), (142, 68, 173)];
        string[] words = ["Red", "Orange", "Yellow", "Green", "Teal", "Blue", "Purple"];
        doc.SetFont("Helvetica", FontStyle.Bold, 15);
        double x = 18;
        for (int i = 0; i < palette.Length; i++)
        {
            var (r, g, b) = palette[i];
            doc.SetTextColor(r, g, b);
            double w = doc.GetStringWidth(words[i]) + 5;
            doc.SetXY(x, y);
            doc.Cell(w, 7, words[i]);
            x += w;
        }
    }

    // Fonts installed on this machine, from a list of well-known families on Windows, macOS and Linux. Each is
    // embedded as a subset holding only the characters drawn.
    private static int InstalledFonts(PdfDocument doc)
    {
        string[] wanted =
        [
            "Georgia", "Palatino Linotype", "Cambria", "Constantia", "Segoe UI", "Calibri", "Candara", "Verdana",
            "Trebuchet MS", "Consolas", "Segoe Script", "Gabriola",
            "Baskerville", "Didot", "Optima", "Futura", "Gill Sans", "Avenir Next", "Menlo", "Charter",
            "DejaVu Serif", "DejaVu Sans", "Liberation Serif", "Noto Serif", "Noto Sans", "Ubuntu", "Cantarell", "DejaVu Sans Mono",
        ];

        var fonts = InstalledFontRegistry();

        doc.AddPage();
        Heading(doc, 16, "Installed fonts");
        doc.SetFont("Helvetica", FontStyle.None, 9.5);
        doc.SetTextColor(Grey);
        doc.SetXY(18, 27);
        doc.MultiCell(174, 4.8, "Found on this machine and embedded as subsets: only the characters on this page are stored. The list differs from machine to machine.");

        double y = 42;
        int shown = 0;
        foreach (string family in wanted)
        {
            if (shown == 11)
                break;
            if (!fonts.TryLookup(family, FontStyle.None, out var entry) || entry is null)
                continue;
            try
            {
                doc.AddFont(entry);
            }
            catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException or NotSupportedException)
            {
                continue; // embedding not allowed, or a file the reader cannot use
            }

            Rule(doc, y);
            doc.SetFont(entry.FamilyName, FontStyle.None, 20);
            doc.SetTextColor(Navy);
            doc.SetXY(18, y + 2.5);
            doc.Cell(110, 9, entry.FamilyName);
            Label(doc, 130, y + 5, Path.GetFileName(entry.FilePath).ToUpperInvariant(), width: 62, align: TextAlign.Right);
            doc.SetFont(entry.FamilyName, FontStyle.None, 11);
            doc.SetTextColor(50, 50, 56);
            doc.SetXY(18, y + 12);
            doc.Cell(0, 5, "The quick brown fox jumps over the lazy dog. 0123456789");
            y += 21;
            shown++;
        }

        if (shown == 0)
        {
            doc.SetFont("Helvetica", FontStyle.Italic, 11);
            doc.SetTextColor(Grey);
            doc.SetXY(18, y);
            doc.Cell(0, 6, "None of the well-known families were found on this machine.");
        }
        return shown;
    }

    // Every font installed on this machine. The registry picks a family's regular face by its weight, so "Segoe UI"
    // is segoeui.ttf rather than its Semibold or Light face.
    private static FontRegistry InstalledFontRegistry()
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

    private static void Heading(PdfDocument doc, double y, string text)
    {
        doc.SetFont("Helvetica", FontStyle.Bold, 15);
        doc.SetTextColor(Navy);
        doc.SetXY(18, y);
        doc.Cell(0, 8, text);
        doc.SetDrawColor(166, 124, 46);
        doc.SetLineWidth(0.5);
        doc.Line(18, y + 8.5, 40, y + 8.5);
    }

    private static void Label(PdfDocument doc, double x, double y, string text, double width = 28, TextAlign align = TextAlign.Left)
    {
        doc.SetFont("Helvetica", FontStyle.Bold, 6.5);
        doc.SetTextColor(Grey);
        doc.SetCharacterSpacing(0.3);
        doc.SetXY(x, y);
        doc.Cell(width, 4, text, align: align);
        doc.SetCharacterSpacing(0);
    }

    private static void Rule(PdfDocument doc, double y)
    {
        doc.SetDrawColor(215, 215, 222);
        doc.SetLineWidth(0.25);
        doc.Line(18, y, 192, y);
    }
}
