// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
// Runs the examples by name:
//   dotnet run --project examples                 lists them
//   dotnet run --project examples -- table        runs one
//   dotnet run --project examples -- all          runs every example
// Each example writes its PDF next to the built program and prints the path.
using TrinePDF.Examples;

// Without a key every feature works and the output carries an "unlicensed" notice. Set your key in the
// TRINEPDF_LICENSE_KEY environment variable, or call TrinePdfLicense.SetKey(...) here. Never put a key in source control.

var examples = new Dictionary<string, (string About, Action Run)>(StringComparer.OrdinalIgnoreCase)
{
    ["hello-world"] = ("One page, one line of text", HelloWorld.Run),
    ["table"] = ("Tables: column widths, spans, styles, repeated headers", TableExample.Run),
    ["headers-footers"] = ("A header and a footer on every page, with page numbers", HeadersAndFooters.Run),
    ["barcodes"] = ("1D and 2D barcodes", BarcodeGeneration.Run),
    ["charts"] = ("Bar, line and pie charts", ChartingExample.Run),
    ["encrypted"] = ("Passwords and permissions", EncryptedPdf.Run),
    ["forms"] = ("Fillable form fields", InteractiveForms.Run),
    ["split-merge"] = ("Split a PDF and merge PDFs", SplitMergeExample.Run),
    ["text-extraction"] = ("Read text back out of a PDF", TextExtractionExample.Run),
    ["pdfa"] = ("PDF/A output", PdfACompliance.Run),
};

if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run --project examples -- <name> | all\n");
    foreach (var (name, example) in examples)
        Console.WriteLine($"  {name,-16} {example.About}");
    return 0;
}

var chosen = args[0].Equals("all", StringComparison.OrdinalIgnoreCase) ? examples.Keys.ToArray() : args;
foreach (string name in chosen)
{
    if (!examples.TryGetValue(name, out var example))
    {
        Console.Error.WriteLine($"No example called '{name}'. Run without arguments for the list.");
        return 1;
    }
    example.Run();
}
return 0;
