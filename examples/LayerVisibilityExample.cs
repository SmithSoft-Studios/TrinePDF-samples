// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates PDF layer (OCG) print/view visibility control.
/// Shows print-only watermarks, screen-only helper text, and toggleable language layers.
/// </summary>
public static class LayerVisibilityExample
{
    public static void Run()
    {
        Console.WriteLine("=== Layer Visibility Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Layer Visibility Example";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.SetAutoPageBreak(true, 25);

        // ── Demo 1: Print-Only Watermark ────────────────────────────────
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Demo 1: Print-Only Watermark", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "This page has a print-only watermark layer.", newLine: true);
        doc.Cell(0, 7, "The watermark is hidden on screen but appears when printed.", newLine: true);
        doc.Ln(5);

        var printLayer = doc.AddPrintOnlyLayer("Print Watermark");
        doc.StartLayer(printLayer);
        doc.SetFont("Helvetica", FontStyle.Bold, 60);
        doc.SetTextColor(200, 200, 200);
        doc.SetXY(25, 130);
        doc.Cell(0, 30, "CONFIDENTIAL", align: TextAlign.Center);
        doc.EndLayer();

        // Reset after watermark
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.SetXY(15, 60);
        doc.Cell(0, 7, "Normal body text continues below the watermark layer.", newLine: true);

        Console.WriteLine("  Demo 1: Print-only watermark layer created");
        Console.WriteLine($"    PrintState = {printLayer.PrintState}, ViewState = {printLayer.ViewState}");

        // ── Demo 2: Screen-Only Helper Text ─────────────────────────────
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Demo 2: Screen-Only Instructions", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "This page has a screen-only instruction layer.", newLine: true);
        doc.Cell(0, 7, "The instruction text is visible on screen but hidden when printed.", newLine: true);
        doc.Ln(5);

        var screenLayer = doc.AddScreenOnlyLayer("Screen Instructions");
        doc.StartLayer(screenLayer);
        doc.SetFont("Helvetica", FontStyle.Italic, 14);
        doc.SetTextColor(0, 0, 200);
        doc.Cell(0, 8, "(This instruction is screen-only)", newLine: true);
        doc.EndLayer();

        // Reset after screen-only text
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "Normal body text is always visible.", newLine: true);

        Console.WriteLine("  Demo 2: Screen-only instruction layer created");
        Console.WriteLine($"    PrintState = {screenLayer.PrintState}, ViewState = {screenLayer.ViewState}");

        // ── Demo 3: Toggleable Language Layers ──────────────────────────
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Demo 3: Toggleable Language Layers", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "Toggle between English and French layers in your PDF viewer.", newLine: true);
        doc.Ln(5);

        var englishLayer = doc.AddLayer("English", isVisible: true);
        var frenchLayer = doc.AddLayer("French", isVisible: false);

        doc.StartLayer(englishLayer);
        doc.SetFont("Helvetica", FontStyle.None, 14);
        doc.SetTextColor(0, 100, 0);
        doc.Cell(0, 8, "Hello! This content is on the English layer.", newLine: true);
        doc.Cell(0, 8, "Toggle layers in your PDF viewer to switch languages.", newLine: true);
        doc.EndLayer();

        doc.StartLayer(frenchLayer);
        doc.SetFont("Helvetica", FontStyle.Italic, 14);
        doc.SetTextColor(0, 0, 150);
        doc.Cell(0, 8, "Bonjour! Ce contenu est sur la couche francaise.", newLine: true);
        doc.Cell(0, 8, "Basculez les couches dans votre lecteur PDF.", newLine: true);
        doc.EndLayer();

        Console.WriteLine("  Demo 3: Toggleable language layers created");
        Console.WriteLine($"    English visible={englishLayer.IsVisible}, French visible={frenchLayer.IsVisible}");

        // ── Save ────────────────────────────────────────────────────────
        var outputPath = Path.Combine(AppContext.BaseDirectory, "layer_visibility_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine();
        Console.WriteLine("  Summary:");
        Console.WriteLine($"    Pages: {doc.Pages.Count}");
        Console.WriteLine($"    Print-only layer: \"{printLayer.Name}\" (PrintState={printLayer.PrintState}, ViewState={printLayer.ViewState})");
        Console.WriteLine($"    Screen-only layer: \"{screenLayer.Name}\" (PrintState={screenLayer.PrintState}, ViewState={screenLayer.ViewState})");
        Console.WriteLine($"    English layer: visible={englishLayer.IsVisible}");
        Console.WriteLine($"    French layer: visible={frenchLayer.IsVisible}");
        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
