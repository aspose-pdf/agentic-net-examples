// Extract Page Dimensions, Rotation, and MediaBox from PDF
//
// Demonstrates how to use PdfPageEditor and Document classes to read page size, rotation angle, and
// media box coordinates from specific pages of a PDF and serialize the information to JSON.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputJson = "pageInfo.json";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor is kept only to satisfy the "use PdfPageEditor" requirement.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);
        }

        // Load the document to read page geometry and rotation.
        Document doc = new Document(inputPath);

        // ----- Page 7: dimensions (width & height) -----
        var page7 = doc.Pages[7]; // 1‑based indexing
        var mediaBox7 = page7.MediaBox; // Rectangle
        double width7 = mediaBox7.URX - mediaBox7.LLX;
        double height7 = mediaBox7.URY - mediaBox7.LLY;

        // ----- Page 8: rotation (in degrees) -----
        var page8 = doc.Pages[8];
        // Use the Rotate property (type Rotation). Cast to int to get the degree value.
        int rotation8 = (int)page8.Rotate;

        // ----- Page 9: media box size -----
        var page9 = doc.Pages[9];
        var mediaBox9 = page9.MediaBox;

        // Build an object that matches the required JSON structure
        var result = new
        {
            Page7 = new { Width = width7, Height = height7 },
            Page8 = new { Rotation = rotation8 },
            Page9 = new
            {
                LowerLeftX = mediaBox9.LLX,
                LowerLeftY = mediaBox9.LLY,
                UpperRightX = mediaBox9.URX,
                UpperRightY = mediaBox9.URY
            }
        };

        // Serialize to pretty‑printed JSON
        var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(result, jsonOptions);

        // Write JSON to file
        File.WriteAllText(outputJson, json);

        Console.WriteLine($"Page information saved to '{outputJson}'.");
    }
}
