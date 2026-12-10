// Extract MediaBox of a PDF Page to JSON
//
// Demonstrates how to use PdfPageEditor to load a PDF, retrieve the MediaBox of a specific page,
// and save the box dimensions to a JSON file.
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
        const string outputJsonPath = "page5_media_box.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        // Load the PDF using PdfPageEditor (Facades API)
        var pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPdfPath);

        // Retrieve the MediaBox of page 5.
        // The box name is provided as a string ("media", "crop", "bleed", "trim", "art").
        // GetPageBoxSize returns a System.Drawing.Rectangle (X, Y, Width, Height).
        Rectangle mediaBox = pageEditor.GetPageBoxSize(5, "media");

        // Prepare an object to serialize to JSON
        var boxInfo = new
        {
            Page = 5,
            BoxType = "MediaBox",
            LowerLeftX = mediaBox.X,
            LowerLeftY = mediaBox.Y,
            UpperRightX = mediaBox.X + mediaBox.Width,
            UpperRightY = mediaBox.Y + mediaBox.Height,
            Width = mediaBox.Width,
            Height = mediaBox.Height
        };

        // Serialize with indentation for readability
        string json = JsonSerializer.Serialize(boxInfo, new JsonSerializerOptions { WriteIndented = true });

        // Write JSON to the output file
        File.WriteAllText(outputJsonPath, json);

        Console.WriteLine($"Media box of page 5 saved to '{outputJsonPath}'.");
    }
}
