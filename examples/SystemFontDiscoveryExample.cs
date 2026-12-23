// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;
using TrinePDF.Fonts;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates discovering system-installed fonts using SystemFontScanner.
/// Scans platform-specific font directories and reports discovered font families,
/// styles, and file paths using OpenFontSharp for metadata reading.
/// </summary>
public static class SystemFontDiscoveryExample
{
    public static void Run()
    {
        Console.WriteLine("=== System Font Discovery Example ===");

        // Step 1: Show platform-specific font directories
        var fontDirs = SystemFontScanner.GetSystemFontDirectories();
        Console.WriteLine($"  Platform font directories ({fontDirs.Count}):");
        foreach (string dir in fontDirs)
        {
            bool exists = Directory.Exists(dir);
            Console.WriteLine($"    {dir} [{(exists ? "found" : "not found")}]");
        }
        Console.WriteLine();

        // Step 2: Scan the first available directory
        var scanner = new SystemFontScanner();
        var allFonts = new List<FontRegistryEntry>();

        foreach (string dir in fontDirs)
        {
            if (!Directory.Exists(dir))
                continue;

            Console.WriteLine($"  Scanning: {dir}");
            int countBefore = allFonts.Count;

            foreach (var entry in scanner.ScanDirectory(dir))
            {
                allFonts.Add(entry);
            }

            int found = allFonts.Count - countBefore;
            Console.WriteLine($"    Found {found} font face(s)");
        }

        Console.WriteLine();
        Console.WriteLine($"  Total font faces discovered: {allFonts.Count}");

        if (allFonts.Count == 0)
        {
            Console.WriteLine("  No fonts found -- skipping summary.");
            Console.WriteLine("  Done.");
            return;
        }

        // Step 3: Group by family name and display summary
        var families = allFonts
            .GroupBy(f => f.FamilyName)
            .OrderBy(g => g.Key)
            .ToList();

        Console.WriteLine($"  Unique font families: {families.Count}");
        Console.WriteLine();

        // Show first 15 families with their styles
        Console.WriteLine("  Sample font families (first 15):");
        int displayCount = Math.Min(15, families.Count);
        for (int i = 0; i < displayCount; i++)
        {
            var family = families[i];
            var styles = family.Select(f => f.Style).Distinct().OrderBy(s => s).ToList();
            string styleList = string.Join(", ", styles.Select(s => s == FontStyle.None ? "Regular" : s.ToString()));
            Console.WriteLine($"    {family.Key} [{styleList}]");
        }

        if (families.Count > 15)
        {
            Console.WriteLine($"    ... and {families.Count - 15} more families");
        }
        Console.WriteLine();

        // Step 4: Show a detailed entry
        var sample = allFonts.First();
        Console.WriteLine("  Detailed entry for first font:");
        Console.WriteLine($"    Family:    {sample.FamilyName}");
        Console.WriteLine($"    Style:     {(sample.Style == FontStyle.None ? "Regular" : sample.Style.ToString())}");
        Console.WriteLine($"    File:      {sample.FilePath}");
        Console.WriteLine($"    FaceIndex: {sample.FaceIndex}");
        Console.WriteLine($"    Source:    {sample.Source}");

        Console.WriteLine("  Done.");
    }
}
