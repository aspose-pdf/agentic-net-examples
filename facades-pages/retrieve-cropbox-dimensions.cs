// Retrieve CropBox Dimensions of a PDF Page
//
// Shows how to open a PDF with PdfPageEditor, obtain the CropBox of page 7, and write the box
// dimensions to a JSON file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Text.Json;
using System.Drawing;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputJsonPath = "page7_cropbox.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // PdfPageEditor implements IDisposable, so wrap it in a using block
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the PDF document
            editor.BindPdf(inputPdfPath);

            // Retrieve the CropBox of page 7 (pages are 1‑based).
            // GetPageBoxSize expects the box name as a string ("crop", "media", "bleed", "trim", "art").
            // It returns a System.Drawing.Rectangle (X, Y, Width, Height).
            Rectangle cropRect = editor.GetPageBoxSize(7, "crop");

            // Prepare an anonymous object for JSON serialization
            var cropInfo = new
            {
                Page = 7,
                Box = "CropBox",
                LowerLeftX = cropRect.X,
                LowerLeftY = cropRect.Y,
                UpperRightX = cropRect.X + cropRect.Width,
                UpperRightY = cropRect.Y + cropRect.Height,
                Width = cropRect.Width,
                Height = cropRect.Height
            };

            // Serialize to formatted JSON
            string json = JsonSerializer.Serialize(cropInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to file
            File.WriteAllText(outputJsonPath, json);
        }

        Console.WriteLine($"Crop box dimensions saved to '{outputJsonPath}'.");
    }
}
