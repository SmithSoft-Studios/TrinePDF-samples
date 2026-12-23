// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates PDF layers (Optional Content Groups / OCG).
/// Creates two layers: "English" (visible by default) and "Spanish" (hidden by default).
/// Content in each layer can be toggled on/off in compatible PDF viewers.
/// </summary>
public static class PdfLayers
{
    public static void Run()
    {
        Console.WriteLine("=== PDF Layers ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title (not in any layer — always visible) ────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "PDF Layers (Optional Content Groups)", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "This document contains two layers. In a PDF viewer that supports " +
            "Optional Content Groups (such as Adobe Acrobat), you can toggle " +
            "each layer on or off independently.");
        doc.Ln(5);

        // ── Create layers ────────────────────────────────────────────────
        // English layer: visible by default
        var englishLayer = doc.AddLayer("English", isVisible: true);

        // Spanish layer: hidden by default
        var spanishLayer = doc.AddLayer("Spanish", isVisible: false);

        // ── English layer content ────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.SetTextColor(0, 0, 128);
        doc.Cell(0, 8, "Layer: English (visible by default)", newLine: true);
        doc.Ln(2);

        doc.StartLayer(englishLayer);

        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "Welcome to TrinePDF!", newLine: true);
        doc.Cell(0, 7, "This text is on the English layer.", newLine: true);
        doc.Cell(0, 7, "Toggle this layer off to hide the English content.", newLine: true);

        doc.EndLayer();
        doc.Ln(8);

        // ── Spanish layer content ────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 13);
        doc.SetTextColor(128, 0, 0);
        doc.Cell(0, 8, "Layer: Spanish (hidden by default)", newLine: true);
        doc.Ln(2);

        doc.StartLayer(spanishLayer);

        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 7, "Bienvenido a TrinePDF!", newLine: true);
        doc.Cell(0, 7, "Este texto esta en la capa de espanol.", newLine: true);
        doc.Cell(0, 7, "Active esta capa para ver el contenido en espanol.", newLine: true);

        doc.EndLayer();
        doc.Ln(8);

        // ── Explanation (always visible) ─────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.SetTextColor(100, 100, 100);
        doc.MultiCell(0, 6,
            "Note: Layer visibility can be controlled in PDF viewers via the " +
            "Layers panel (View > Navigation > Layers in Adobe Acrobat). " +
            "The English layer is visible by default, while the Spanish layer " +
            "starts hidden. Both can be toggled independently.");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "pdf_layers.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
