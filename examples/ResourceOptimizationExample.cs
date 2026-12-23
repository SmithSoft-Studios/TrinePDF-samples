// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Merge;
using TrinePDF.Optimization;
using TrinePDF.Reader;

namespace TrinePDF.Examples;

/// <summary>
/// Resource sharing, the speed/size preferences, and what the operation report tells you.
/// </summary>
public static class ResourceOptimizationExample
{
    public static void Run()
    {
        Console.WriteLine("=== Resource Optimization ===");

        var outputDir = AppContext.BaseDirectory;
        var logoPath = FindAsset("banner.png");

        if (logoPath is null)
        {
            Console.WriteLine("  assets/banner.png not found; skipping.");
            return;
        }

        SharingWithinOneDocument(logoPath, outputDir);
        SharingAcrossAMerge(logoPath, outputDir);
        ScopingOnSplit(logoPath, outputDir);
    }

    /// <summary>
    /// Drawing one image on several pages embeds it once.
    /// </summary>
    private static void SharingWithinOneDocument(string logoPath, string outputDir)
    {
        Console.WriteLine("\n-- One image on four pages --");

        foreach (var preference in new[]
        {
            OptimizationPreference.SpeedFirst,
            OptimizationPreference.Default,
        })
        {
            var doc = new PdfDocument { OptimizationPreference = preference };

            for (int i = 0; i < 4; i++)
            {
                doc.AddPage();
                doc.SetFont("Helvetica", FontStyle.None, 12);
                doc.SetXY(20, 20);
                doc.Write(5, $"Page {i + 1}");
                doc.Image(logoPath, 20, 40, 60, 0);
            }

            var path = Path.Combine(outputDir, $"optimization-{preference.Level}.pdf");
            doc.Save(path);

            Console.WriteLine($"  {preference.Level,-10} {new FileInfo(path).Length,10:N0} bytes");
        }

        Console.WriteLine("  SpeedFirst embeds one copy per placement; Default embeds one in total.");
    }

    /// <summary>
    /// Documents built from the same template share their common resources on merge.
    /// </summary>
    private static void SharingAcrossAMerge(string logoPath, string outputDir)
    {
        Console.WriteLine("\n-- Merging ten copies of one statement --");

        var statement = BuildStatement(logoPath);

        var merger = new PdfMerger(OptimizationPreference.Default);
        for (int i = 0; i < 10; i++)
            merger.AddDocument(statement);

        var (bytes, report) = merger.ToArrayWithReport();
        File.WriteAllBytes(Path.Combine(outputDir, "optimization-merged.pdf"), bytes);

        Console.WriteLine($"  input total : {statement.Length * 10L,10:N0} bytes");
        Console.WriteLine($"  merged      : {bytes.Length,10:N0} bytes");
        Console.WriteLine($"  shared      : {report.ResourcesShared} resources, "
                        + $"{report.BytesSavedBySharing:N0} bytes saved");
        Console.WriteLine($"  visual output altered: {(report.VisualOutputAltered ? "yes" : "no")}");
    }

    /// <summary>
    /// An extracted page carries only the resources it actually draws with.
    /// </summary>
    private static void ScopingOnSplit(string logoPath, string outputDir)
    {
        Console.WriteLine("\n-- Extracting a text-only page --");

        var doc = new PdfDocument();
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetXY(20, 20);
        doc.Write(5, "Page with a picture");
        doc.Image(logoPath, 20, 40, 60, 0);

        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetXY(20, 20);
        doc.Write(5, "Text-only page");

        using var ms = new MemoryStream();
        doc.Save(ms);
        var source = ms.ToArray();

        var reader = PdfReader.Open(source);
        var (extracted, report) = PdfSplitter.SplitWithReport(reader, 1, 1);
        File.WriteAllBytes(Path.Combine(outputDir, "optimization-extract.pdf"), extracted);

        Console.WriteLine($"  source      : {source.Length,10:N0} bytes (2 pages)");
        Console.WriteLine($"  extract     : {extracted.Length,10:N0} bytes (page 2 only)");
        Console.WriteLine($"  elapsed     : {report.Elapsed.TotalMilliseconds:F0} ms");
        Console.WriteLine("  The image stays behind because page 2 never draws it.");
    }

    private static byte[] BuildStatement(string logoPath)
    {
        var doc = new PdfDocument();
        doc.AddPage();
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetXY(20, 20);
        doc.Write(5, "Statement");
        doc.Image(logoPath, 20, 40, 60, 0);

        using var ms = new MemoryStream();
        doc.Save(ms);
        return ms.ToArray();
    }

    /// <summary>Walks up from the binary to find the repository assets folder.</summary>
    private static string? FindAsset(string fileName)
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);

        while (dir is not null)
        {
            var candidate = Path.Combine(dir.FullName, "assets", fileName);
            if (File.Exists(candidate))
                return candidate;

            dir = dir.Parent;
        }

        return null;
    }
}
