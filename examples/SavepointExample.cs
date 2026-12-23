// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates the savepoint/restore mechanism for document state.
/// Creates a savepoint, makes changes (font, color, position), then restores
/// to the saved state and verifies the restoration by writing at the original position.
/// </summary>
public static class SavepointExample
{
    public static void Run()
    {
        Console.WriteLine("=== Savepoint Example ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Savepoint Example";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.SetAutoPageBreak(true, 25);
        doc.AddPage();

        // Title
        doc.SetFont("Helvetica", FontStyle.Bold, 20);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Savepoint / Restore Example", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // ── Step 1: Set up initial state ──────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        doc.SetFillColor(255, 255, 255);
        doc.SetXY(15, 40);

        double initialX = doc.GetX();
        double initialY = doc.GetY();

        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(0, 100, 0);
        doc.Cell(0, 7, "Step 1: Initial State", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);
        doc.Cell(0, 6, $"  Position: X={initialX:F1}, Y={initialY:F1}", newLine: true);
        doc.Cell(0, 6, "  Font: Helvetica, 12pt, Regular", newLine: true);
        doc.Cell(0, 6, "  Text color: Black (0, 0, 0)", newLine: true);
        doc.Ln(5);

        // ── Step 2: Create savepoint ──────────────────────────────────────
        // Reset to our "known" state before capturing
        doc.SetFont("Helvetica", FontStyle.None, 12);
        doc.SetTextColor(0, 0, 0);
        double savepointY = doc.GetY();
        doc.SetXY(15, savepointY);

        var snapshot = doc.CreateSavepoint();

        Console.WriteLine($"  Savepoint captured at X={snapshot.CursorX:F1}, Y={snapshot.CursorY:F1}");
        Console.WriteLine($"  Font: {snapshot.FontFamily} {snapshot.FontSize}pt {snapshot.FontStyle}");
        Console.WriteLine($"  Text color: {snapshot.TextColor}");

        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(0, 100, 0);
        doc.Cell(0, 7, "Step 2: Savepoint Created", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);
        doc.Cell(0, 6, $"  Captured at: X={snapshot.CursorX:F1}, Y={snapshot.CursorY:F1}", newLine: true);
        doc.Cell(0, 6, $"  Font: {snapshot.FontFamily} {snapshot.FontSize}pt {snapshot.FontStyle}", newLine: true);
        doc.Ln(5);

        // ── Step 3: Make changes ──────────────────────────────────────────
        doc.SetFont("Courier", FontStyle.Bold, 16);
        doc.SetTextColor(200, 0, 0);
        doc.SetXY(50, 120);

        double changedX = doc.GetX();
        double changedY = doc.GetY();

        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(200, 0, 0);
        doc.Cell(0, 7, "Step 3: After Changes (different font, color, position)", newLine: true);
        doc.SetFont("Courier", FontStyle.Bold, 14);
        doc.Cell(0, 8, "  This text is in Courier Bold 14pt, RED", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);
        doc.Cell(0, 6, $"  Position moved to: X={changedX:F1}, Y={changedY:F1}", newLine: true);
        doc.Cell(0, 6, "  Font: Courier, 16pt, Bold", newLine: true);
        doc.Cell(0, 6, "  Text color: Red (200, 0, 0)", newLine: true);
        doc.Ln(5);

        // ── Step 4: Restore savepoint ─────────────────────────────────────
        doc.RestoreSavepoint(snapshot);

        double restoredX = doc.GetX();
        double restoredY = doc.GetY();

        Console.WriteLine($"  Restored to X={restoredX:F1}, Y={restoredY:F1}");

        // After restore, we are back at the savepoint position with original font/color.
        // Write text that proves restoration — it should appear at the savepoint position
        // with the original Helvetica/12pt/black style.
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(0, 100, 0);
        doc.Cell(0, 7, "Step 4: After Restore (state is back to savepoint)", newLine: true);
        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetTextColor(30, 30, 30);
        doc.Cell(0, 6, $"  Restored position: X={restoredX:F1}, Y={restoredY:F1}", newLine: true);
        doc.Cell(0, 6, $"  Expected position: X={snapshot.CursorX:F1}, Y={snapshot.CursorY:F1}", newLine: true);
        doc.Cell(0, 6, $"  Font restored: {snapshot.FontFamily} {snapshot.FontSize}pt {snapshot.FontStyle}", newLine: true);
        doc.Cell(0, 6, $"  Color restored: {snapshot.TextColor}", newLine: true);
        doc.Ln(3);

        bool positionMatch = Math.Abs(restoredX - snapshot.CursorX) < 0.01
                          && Math.Abs(restoredY - snapshot.CursorY) < 0.01;
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.SetTextColor(positionMatch ? 0 : 200, positionMatch ? 128 : 0, 0);
        doc.Cell(0, 7, positionMatch
            ? "  PASS: Position correctly restored!"
            : "  FAIL: Position mismatch after restore", newLine: true);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "savepoint_example.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
