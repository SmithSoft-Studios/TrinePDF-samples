// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates barcode generation.
/// Shows Barcode1D (Code128) and Barcode2D (QRCode and DataMatrix) with labels.
/// </summary>
public static class BarcodeGeneration
{
    public static void Run()
    {
        Console.WriteLine("=== Barcode Generation ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Barcode Generation", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // ── 1D Barcode: Code128 ──────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "1. Code128 Barcode (1D)", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 6, "Data: \"TrinePDF-1234567890\"", newLine: true);
        doc.Ln(2);

        // Render a 1D barcode at position (15, 55), 100mm wide, 20mm tall
        doc.Barcode1D("TrinePDF-1234567890", BarcodeType.Code128, 15, 55, 100, 20);

        // ── 2D Barcode: QR Code ──────────────────────────────────────────
        doc.SetXY(15, 85);
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "2. QR Code (2D)", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 6, "Data: \"https://trinepdf.smithsoft.co.za/\"", newLine: true);
        doc.Ln(2);

        // Render a QR code at position (15, 105), size 40mm
        doc.Barcode2D("https://trinepdf.smithsoft.co.za/", BarcodeType.QRCode, 15, 105, 40);

        // Label next to QR code
        doc.SetXY(60, 120);
        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.Cell(80, 6, "Scan to visit the TrinePDF repository", newLine: false);

        // ── 2D Barcode: DataMatrix ───────────────────────────────────────
        doc.SetXY(15, 155);
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "3. DataMatrix (2D)", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 6, "Data: \"TrinePDF-DataMatrix-Test\"", newLine: true);
        doc.Ln(2);

        // Render a DataMatrix at position (15, 175), size 30mm
        doc.Barcode2D("TrinePDF-DataMatrix-Test", BarcodeType.DataMatrix, 15, 175, 30);

        // Label next to DataMatrix
        doc.SetXY(50, 187);
        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.Cell(80, 6, "DataMatrix barcode for compact data encoding", newLine: false);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "barcode_generation.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
