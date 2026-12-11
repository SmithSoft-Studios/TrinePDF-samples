// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates PDF encryption and access permissions.
/// Creates an AES-256 encrypted PDF with user/owner passwords and restricted permissions.
/// </summary>
public static class EncryptedPdf
{
    public static void Run()
    {
        Console.WriteLine("=== Encrypted PDF ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.Title = "Encrypted Document";
        doc.Author = "TrinePDF";

        // ── Set encryption ───────────────────────────────────────────────
        // AES-256 encryption with:
        //   - User password: "user123"  (required to open the document)
        //   - Owner password: "owner456" (required for full access)
        //   - Permissions: AllowPrint and AllowCopy only
        doc.SetProtection(
            EncryptionAlgorithm.AES_256,
            "user123",
            "owner456",
            PdfPermissions.AllowPrint | PdfPermissions.AllowCopy
        );

        // ── Page content ─────────────────────────────────────────────────
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 12, "Encrypted PDF Document", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.MultiCell(0, 6,
            "This document is protected with AES-256 encryption. It requires " +
            "a password to open. The following permissions are configured:");
        doc.Ln(5);

        // List the permissions
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(10, 7, "", newLine: false);
        doc.SetFont("Helvetica", FontStyle.None, 11);

        doc.SetFillColor(220, 255, 220);
        doc.Cell(0, 7, "  [ALLOWED]  Printing", border: false, fill: true, newLine: true);
        doc.Ln(1);

        doc.Cell(0, 7, "  [ALLOWED]  Copying text and images", border: false, fill: true, newLine: true);
        doc.Ln(1);

        doc.SetFillColor(255, 220, 220);
        doc.Cell(0, 7, "  [DENIED]   Modifying content", border: false, fill: true, newLine: true);
        doc.Ln(1);

        doc.Cell(0, 7, "  [DENIED]   Annotating", border: false, fill: true, newLine: true);
        doc.Ln(1);

        doc.Cell(0, 7, "  [DENIED]   Form filling", border: false, fill: true, newLine: true);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(0, 7, "Credentials:", newLine: true);
        doc.Ln(2);
        doc.SetFont("Courier", FontStyle.None, 11);
        doc.Cell(0, 7, "  User password:  user123", newLine: true);
        doc.Cell(0, 7, "  Owner password: owner456", newLine: true);
        doc.Ln(5);

        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.SetTextColor(100, 100, 100);
        doc.MultiCell(0, 6,
            "Note: The user password is needed to open the document. The owner " +
            "password grants full access including the ability to change permissions. " +
            "Some PDF viewers may not enforce all permission restrictions.");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "encrypted_pdf.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
