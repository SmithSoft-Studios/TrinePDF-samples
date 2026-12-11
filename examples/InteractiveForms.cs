// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates interactive PDF form fields.
/// Creates text fields, a checkbox, and a dropdown, each labeled with Cell text.
/// </summary>
public static class InteractiveForms
{
    public static void Run()
    {
        Console.WriteLine("=== Interactive Forms ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Interactive Form Fields", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 6, "Fill in the form below. Fields are interactive in compatible PDF viewers.", newLine: true);
        doc.Ln(5);

        // ── Name field ───────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(35, 8, "Full Name:", newLine: false);

        // Draw a visual placeholder rectangle for the text field
        doc.SetDrawColor(150, 150, 150);
        doc.Rect(50, doc.GetY(), 80, 8, DrawStyle.Stroke);

        // Place the interactive text field on top
        doc.TextField("fullName", 50, doc.GetY(), 80, 8, "John Doe");
        doc.Ln(12);

        // ── Email field ──────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(35, 8, "Email:", newLine: false);

        doc.Rect(50, doc.GetY(), 80, 8, DrawStyle.Stroke);
        doc.TextField("email", 50, doc.GetY(), 80, 8, "user@example.com");
        doc.Ln(12);

        // ── Agree checkbox ───────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(35, 8, "I Agree:", newLine: false);

        // Draw a visual checkbox square
        doc.Rect(50, doc.GetY() + 1, 5, 5, DrawStyle.Stroke);

        // Place the interactive checkbox (default: checked)
        doc.CheckboxField("agreeTerms", 50, doc.GetY() + 1, 5, true);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.SetXY(58, doc.GetY());
        doc.Cell(100, 8, "I accept the terms and conditions", newLine: false);
        doc.Ln(12);

        // ── Country dropdown ─────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        doc.Cell(35, 8, "Country:", newLine: false);

        doc.Rect(50, doc.GetY(), 60, 8, DrawStyle.Stroke);

        string[] countries = ["United States", "United Kingdom", "Canada", "Germany", "France", "Australia", "Japan"];
        doc.DropdownField("country", 50, doc.GetY(), 60, 8, countries, "United States");
        doc.Ln(15);

        // ── Summary note ─────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.SetTextColor(100, 100, 100);
        doc.MultiCell(0, 6,
            "Note: Interactive form fields require a PDF viewer that supports AcroForms " +
            "(e.g., Adobe Acrobat Reader). The fields above are defined as PDF form " +
            "annotations and will be editable when opened in a compatible viewer.");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "interactive_forms.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
