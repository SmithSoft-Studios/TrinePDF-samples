// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
// Quickstart for the TrinePDF.Markdown package: a heading and a table converted to PDF in lightweight mode
// (the default; no browser needed).
using TrinePDF.Markdown;
using TrinePDF.Reader;

const string markdown = """
    # Shopping list

    | Fruit  | Qty |
    |--------|-----|
    | Apples | 3   |
    | Pears  | 5   |
    """;

MarkdownConversionResult result = MarkdownToPdf.ConvertToBytes(markdown);
File.WriteAllBytes("quickstart-markdown.pdf", result.OutputBytes!);
Console.WriteLine($"{result.PageCount} page(s)");

string text = PdfReader.Open(result.OutputBytes!).ExtractText(0);
Console.WriteLine(text);

string[] expected = ["Shopping list", "Fruit", "Qty", "Apples", "3", "Pears", "5"];
string[] missing = expected.Where(e => !text.Contains(e, StringComparison.Ordinal)).ToArray();
if (missing.Length > 0 || result.PageCount != 1)
{
    Console.Error.WriteLine(
        $"FAIL: pages={result.PageCount}, extracted text is missing: {string.Join(", ", missing)}");
    return 1;
}

Console.WriteLine("OK: Quickstart.Markdown");
return 0;
