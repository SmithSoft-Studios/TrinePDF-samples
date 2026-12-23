// Copyright (c) 2026 SmithSoft (Pty) Ltd. Licensed under the TrinePDF License.
using TrinePDF.Core;

namespace TrinePDF.Examples;

/// <summary>
/// Demonstrates image embedding.
/// Creates a minimal PNG in-memory (raw bytes) and embeds it via Image(byte[], ...).
/// Also demonstrates ImageSvg with a simple SVG string containing a rect and circle.
/// </summary>
public static class ImageEmbed
{
    public static void Run()
    {
        Console.WriteLine("=== Image Embed ===");

        using var doc = new PdfDocument(PageOrientation.Portrait, PdfUnit.Millimeters, PageSize.A4);
        doc.SetMargins(15, 15, 15);
        doc.AddPage();

        // ── Title ────────────────────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 16);
        doc.SetTextColor(0, 0, 0);
        doc.Cell(0, 10, "Image Embedding Examples", newLine: true, align: TextAlign.Center);
        doc.Ln(8);

        // ── Section 1: Raster image from byte array ──────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.Cell(0, 8, "1. PNG Image from Byte Array", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 6, "A 4x4 pixel red/blue checkerboard pattern generated in memory:", newLine: true);
        doc.Ln(2);

        // Generate a minimal valid PNG (4x4 pixels, red/blue checkerboard)
        byte[] pngBytes = CreateMinimalPng();

        // Embed the PNG at position (15, 60) with 40x40mm display size
        doc.Image(pngBytes, ImageFormat.PNG, 15, 60, 40, 40);

        // Label next to the image
        doc.SetXY(60, 75);
        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.Cell(80, 6, "4x4 checkerboard PNG, scaled to 40x40mm", newLine: false);

        // ── Section 2: SVG image ─────────────────────────────────────────
        doc.SetFont("Helvetica", FontStyle.Bold, 12);
        doc.SetXY(15, 110);
        doc.Cell(0, 8, "2. Inline SVG Image", newLine: true);
        doc.Ln(2);

        doc.SetFont("Helvetica", FontStyle.None, 10);
        doc.Cell(0, 6, "An SVG containing a rectangle and a circle:", newLine: true);
        doc.Ln(2);

        // Simple SVG content with a blue rectangle and a red circle
        string svgContent = """
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 200 100">
              <rect x="10" y="10" width="80" height="80" fill="#3366CC" stroke="#000" stroke-width="2"/>
              <circle cx="150" cy="50" r="40" fill="#CC3333" stroke="#000" stroke-width="2"/>
            </svg>
            """;

        // Render the SVG at position (15, 130) with 80x40mm display size
        doc.ImageSvg(svgContent, 15, 130, 80, 40);

        // Label below the SVG
        doc.SetXY(15, 175);
        doc.SetFont("Helvetica", FontStyle.Italic, 10);
        doc.Cell(100, 6, "SVG with blue rectangle and red circle", newLine: true);

        var outputPath = Path.Combine(AppContext.BaseDirectory, "image_embed.pdf");
        doc.Save(outputPath);

        Console.WriteLine($"  Saved to: {outputPath}");
    }

    /// <summary>
    /// Creates a minimal valid PNG file (4x4 pixels, RGB, red/blue checkerboard).
    /// This builds the PNG binary format manually: signature, IHDR, IDAT, IEND.
    /// </summary>
    private static byte[] CreateMinimalPng()
    {
        using var ms = new MemoryStream();
        using var bw = new BinaryWriter(ms);

        // PNG signature (8 bytes)
        bw.Write(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });

        // IHDR chunk: 4x4 pixels, 8-bit RGB
        byte[] ihdrData = [
            0, 0, 0, 4,   // width = 4
            0, 0, 0, 4,   // height = 4
            8,             // bit depth = 8
            2,             // color type = RGB
            0,             // compression
            0,             // filter
            0              // interlace
        ];
        WriteChunk(bw, "IHDR", ihdrData);

        // Build raw image data: each row has a filter byte (0=None) + 4 pixels * 3 bytes
        // Red = (255, 0, 0), Blue = (0, 0, 255)
        byte[] rawData = new byte[4 * (1 + 4 * 3)]; // 4 rows
        for (int row = 0; row < 4; row++)
        {
            int offset = row * 13; // 1 filter + 12 pixel bytes
            rawData[offset] = 0;   // filter: None
            for (int col = 0; col < 4; col++)
            {
                int pixOffset = offset + 1 + col * 3;
                bool isRed = (row + col) % 2 == 0;
                rawData[pixOffset]     = isRed ? (byte)255 : (byte)0;   // R
                rawData[pixOffset + 1] = 0;                              // G
                rawData[pixOffset + 2] = isRed ? (byte)0   : (byte)255; // B
            }
        }

        // Compress with zlib (deflate)
        byte[] compressedData;
        using (var compressStream = new MemoryStream())
        {
            // zlib header: CMF=0x78, FLG=0x01 (no dict, level 0)
            compressStream.WriteByte(0x78);
            compressStream.WriteByte(0x01);

            using (var deflate = new System.IO.Compression.DeflateStream(
                compressStream, System.IO.Compression.CompressionLevel.Fastest, leaveOpen: true))
            {
                deflate.Write(rawData, 0, rawData.Length);
            }

            // Adler-32 checksum of raw data
            uint adler = Adler32(rawData);
            compressStream.WriteByte((byte)(adler >> 24));
            compressStream.WriteByte((byte)(adler >> 16));
            compressStream.WriteByte((byte)(adler >> 8));
            compressStream.WriteByte((byte)(adler));

            compressedData = compressStream.ToArray();
        }

        WriteChunk(bw, "IDAT", compressedData);

        // IEND chunk (empty)
        WriteChunk(bw, "IEND", []);

        return ms.ToArray();
    }

    private static void WriteChunk(BinaryWriter bw, string type, byte[] data)
    {
        // Length (big-endian)
        bw.Write(ToBigEndian((uint)data.Length));

        // Type (4 ASCII bytes)
        byte[] typeBytes = System.Text.Encoding.ASCII.GetBytes(type);
        bw.Write(typeBytes);

        // Data
        if (data.Length > 0) bw.Write(data);

        // CRC32 over type + data
        byte[] crcInput = new byte[4 + data.Length];
        Array.Copy(typeBytes, 0, crcInput, 0, 4);
        Array.Copy(data, 0, crcInput, 4, data.Length);
        uint crc = Crc32(crcInput);
        bw.Write(ToBigEndian(crc));
    }

    private static byte[] ToBigEndian(uint value) =>
    [
        (byte)(value >> 24),
        (byte)(value >> 16),
        (byte)(value >> 8),
        (byte)value
    ];

    private static uint Adler32(byte[] data)
    {
        uint a = 1, b = 0;
        foreach (byte val in data)
        {
            a = (a + val) % 65521;
            b = (b + a) % 65521;
        }
        return (b << 16) | a;
    }

    private static uint Crc32(byte[] data)
    {
        uint crc = 0xFFFFFFFF;
        foreach (byte val in data)
        {
            crc ^= val;
            for (int i = 0; i < 8; i++)
                crc = (crc >> 1) ^ ((crc & 1) * 0xEDB88320);
        }
        return crc ^ 0xFFFFFFFF;
    }
}
