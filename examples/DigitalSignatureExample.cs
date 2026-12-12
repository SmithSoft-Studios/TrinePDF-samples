// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates the digital signature API in TrinePDF.
/// Creates a self-signed certificate, builds a PDF with a signature field,
/// and signs the document using PdfDocument.SignToBytes with PKCS#7 detached signatures.
/// </summary>
public static class DigitalSignatureExample
{
    public static void Run()
    {
        Console.WriteLine("=== Digital Signature Example ===");

        // Step 1: Create a self-signed certificate for demonstration
        using var rsa = RSA.Create(2048);
        var certRequest = new CertificateRequest(
            "CN=TrinePDF Demo Signer, O=SmithSoft, C=AU",
            rsa,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1);

        certRequest.CertificateExtensions.Add(
            new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, critical: true));

        using var certificate = certRequest.CreateSelfSigned(
            DateTimeOffset.UtcNow.AddMinutes(-5),
            DateTimeOffset.UtcNow.AddYears(1));

        Console.WriteLine($"  Created self-signed certificate:");
        Console.WriteLine($"    Subject: {certificate.Subject}");
        Console.WriteLine($"    Thumbprint: {certificate.Thumbprint}");
        Console.WriteLine($"    Valid: {certificate.NotBefore:yyyy-MM-dd} to {certificate.NotAfter:yyyy-MM-dd}");
        Console.WriteLine();

        // Step 2: Create a PDF document with a signature field
        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.Title = "Digitally Signed Document";
        doc.Author = "TrinePDF";
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        doc.SetFont("Helvetica", FontStyle.Bold, 18);
        doc.SetTextColor(0, 51, 102);
        doc.Cell(0, 12, "Digitally Signed Document", newLine: true, align: TextAlign.Center);
        doc.Ln(10);

        doc.SetFont("Helvetica", FontStyle.None, 11);
        doc.SetTextColor(30, 30, 30);
        doc.MultiCell(0, 6,
            "This document demonstrates digital signature capabilities in TrinePDF. " +
            "A PKCS#7 detached signature is computed over the document bytes and embedded " +
            "in a signature field. The signature can be validated by any PDF viewer that " +
            "supports Adobe.PPKLite / adbe.pkcs7.detached signatures.");
        doc.Ln(8);

        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "Signature Details:", newLine: true);
        doc.Ln(3);

        doc.SetFont("Courier", FontStyle.None, 10);
        doc.Cell(0, 6, $"  Signer:    TrinePDF Demo Signer", newLine: true);
        doc.Cell(0, 6, $"  Reason:    Example demonstration", newLine: true);
        doc.Cell(0, 6, $"  Location:  Melbourne, Australia", newLine: true);
        doc.Cell(0, 6, $"  Algorithm: SHA-256 with RSA", newLine: true);
        doc.Ln(10);

        // The field's location does not create a visible cryptographic signature appearance.
        doc.SignatureField("Signature1", 15, 120, 80, 25);

        doc.SetFont("Helvetica", FontStyle.Italic, 9);
        doc.SetTextColor(120, 120, 120);
        doc.SetXY(15, 148);
        doc.Cell(0, 5, "This example uses a self-signed certificate; identity trust is not established.", newLine: true);

        byte[] signedPdf = doc.SignToBytes("Signature1", certificate,
            signerName: "TrinePDF Demo Signer",
            reason: "Example demonstration",
            location: "Melbourne, Australia");
        File.WriteAllBytes("digital-signature.pdf", signedPdf);
        Console.WriteLine($"  Wrote digital-signature.pdf: {signedPdf.Length:N0} bytes");
        Console.WriteLine("  Only the returned bytes are signed; later Save/ToByteArray calls generate unsigned output.");
        Console.WriteLine("  This demo does not provide certificate trust, a trusted timestamp, LTV or PAdES certification.");
        Console.WriteLine("  Done.");
    }
}
