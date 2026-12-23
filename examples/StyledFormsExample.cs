// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Colors;
using TrinePDF.Core;
using TrinePDF.Forms;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates styled AcroForm fields with custom colors, fonts, borders,
/// JavaScript actions, submit/reset buttons, and all 11 field types.
/// </summary>
public static class StyledFormsExample
{
    public static void Run()
    {
        Console.WriteLine("=== Styled AcroForm Fields ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Styled Form Fields Demo", newLine: true, align: TextAlign.Center);
        doc.Ln(5);

        // ── Define styles ────────────────────────────────────────────────
        var inputStyle = new AcroFormFieldStyle
        {
            BackgroundColor = PdfColor.RGB(245, 248, 255),
            BorderColor = PdfColor.RGB(0, 80, 160),
            TextColor = PdfColor.RGB(0, 0, 0),
            FontSize = 11,
            BorderWidth = 1,
            BorderStyle = AcroBorderStyle.Solid,
            TextAlignment = TextAlign.Left
        };

        var requiredStyle = new AcroFormFieldStyle
        {
            BackgroundColor = PdfColor.RGB(255, 255, 230),
            BorderColor = PdfColor.RGB(200, 0, 0),
            TextColor = PdfColor.RGB(0, 0, 0),
            FontSize = 11,
            BorderWidth = 2,
            BorderStyle = AcroBorderStyle.Solid,
            IsRequired = true
        };

        var readonlyStyle = new AcroFormFieldStyle
        {
            BackgroundColor = PdfColor.RGB(230, 230, 230),
            BorderColor = PdfColor.RGB(180, 180, 180),
            FontSize = 11,
            IsReadOnly = true
        };

        var submitStyle = new AcroFormFieldStyle
        {
            BackgroundColor = PdfColor.RGB(0, 120, 215),
            BorderColor = PdfColor.RGB(0, 80, 160),
            TextColor = PdfColor.RGB(255, 255, 255),
            FontSize = 12,
            Caption = "Submit Form",
            RolloverCaption = "Click to Submit"
        };

        var resetStyle = new AcroFormFieldStyle
        {
            BackgroundColor = PdfColor.RGB(220, 53, 69),
            BorderColor = PdfColor.RGB(180, 40, 50),
            TextColor = PdfColor.RGB(255, 255, 255),
            FontSize = 12,
            Caption = "Reset All"
        };

        // ── Form fields ──────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        double y = doc.GetY();

        // Text field (required)
        doc.Cell(35, 8, "Name *:", newLine: false);
        doc.TextField("name", 50, y, 80, 8, style: requiredStyle);
        doc.Ln(12);

        // Text field (normal)
        y = doc.GetY();
        doc.Cell(35, 8, "Email:", newLine: false);
        doc.TextField("email", 50, y, 80, 8, style: inputStyle);
        doc.Ln(12);

        // Password field
        y = doc.GetY();
        doc.Cell(35, 8, "Password:", newLine: false);
        doc.PasswordField("password", 50, y, 80, 8, style: inputStyle);
        doc.Ln(12);

        // Comb field (ZIP code)
        y = doc.GetY();
        doc.Cell(35, 8, "ZIP Code:", newLine: false);
        doc.CombTextField("zip", 50, y, 40, 8, maxLength: 5, style: inputStyle);
        doc.Ln(12);

        // Checkbox
        y = doc.GetY();
        doc.Cell(35, 8, "Agree:", newLine: false);
        doc.CheckboxField("agree", 50, y + 1, 5, style: inputStyle);
        doc.SetFont("Helvetica", FontStyle.None, 9);
        doc.SetXY(58, y);
        doc.Cell(100, 8, "I accept the terms and conditions");
        doc.Ln(12);

        // Dropdown
        doc.SetFont("Helvetica", FontStyle.Bold, 11);
        y = doc.GetY();
        doc.Cell(35, 8, "Country:", newLine: false);
        doc.DropdownField("country", 50, y, 80, 8,
            ["United States", "Canada", "United Kingdom", "Germany"], "United States",
            style: inputStyle);
        doc.Ln(12);

        // Radio buttons
        y = doc.GetY();
        doc.Cell(35, 8, "Plan:", newLine: false);
        doc.RadioButtonGroupField("plan", 50, y, 5, ["Basic", "Pro", "Enterprise"],
            defaultIndex: 1, style: inputStyle);
        doc.Ln(20);

        // Multi-line text field
        y = doc.GetY();
        doc.Cell(35, 8, "Notes:", newLine: false);
        doc.MultiLineTextField("notes", 50, y, 130, 30, style: inputStyle);
        doc.Ln(35);

        // File select
        y = doc.GetY();
        doc.Cell(35, 8, "Attach:", newLine: false);
        doc.FileSelectField("attachment", 50, y, 130, 8, style: inputStyle);
        doc.Ln(12);

        // List box
        y = doc.GetY();
        doc.Cell(35, 8, "Colors:", newLine: false);
        doc.ListBoxField("colors", 50, y, 80, 25,
            ["Red", "Green", "Blue", "Yellow", "Purple"],
            isMultiSelect: true, style: inputStyle);
        doc.Ln(30);

        // Combo box (editable)
        y = doc.GetY();
        doc.Cell(35, 8, "Font:", newLine: false);
        doc.ComboBoxField("font", 50, y, 80, 8,
            ["Helvetica", "Courier", "Times-Roman"],
            isEditable: true, style: inputStyle);
        doc.Ln(12);

        // Calculated total (readonly)
        y = doc.GetY();
        doc.Cell(35, 8, "Total:", newLine: false);
        doc.TextField("total", 50, y, 80, 8, "0.00", style: readonlyStyle);
        doc.SetFieldAction("total", FieldEvent.Calculate, "event.value = '42.00';");
        doc.SetCalculationOrder("total");
        doc.Ln(12);

        // Signature placeholder
        y = doc.GetY();
        doc.Cell(35, 8, "Signature:", newLine: false);
        doc.SignatureField("sig", 50, y, 80, 20, style: readonlyStyle);
        doc.Ln(25);

        // ── Action buttons ───────────────────────────────────────────────
        y = doc.GetY();
        doc.PushButtonField("submitBtn", "Submit", 50, y, 40, 10, style: submitStyle);
        doc.SetSubmitAction("submitBtn", "https://example.com/submit", SubmitFormat.Html);

        doc.PushButtonField("resetBtn", "Reset", 95, y, 40, 10, style: resetStyle);
        doc.SetResetAction("resetBtn");

        // ── Document-level JavaScript ────────────────────────────────────
        doc.AddJavaScript("formInit", "console.println('Styled form loaded successfully.');");

        // ── Keystroke validation ─────────────────────────────────────────
        doc.SetFieldAction("email", FieldEvent.Validate,
            "if (event.value && event.value.indexOf('@') < 0) { app.alert('Please enter a valid email.'); event.rc = false; }");

        var outputPath = Path.Combine(AppContext.BaseDirectory, "styled_forms.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }
}
