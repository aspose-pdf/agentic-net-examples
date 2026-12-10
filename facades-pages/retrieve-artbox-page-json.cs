// Retrieve ArtBox of a PDF Page and Save to JSON
//
// Shows how to open a PDF with PdfPageEditor, obtain the ArtBox of page 2, and serialize its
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
        const string outputJsonPath = "page2_artbox.json";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"File not found: {inputPdfPath}");
            return;
        }

        try
        {
            // PdfPageEditor implements IDisposable, so wrap it in a using block.
            using (PdfPageEditor pageEditor = new PdfPageEditor())
            {
                // Load the PDF document.
                pageEditor.BindPdf(inputPdfPath);

                // Retrieve the ArtBox of page 2.
                // GetPageBoxSize expects the box name as a string ("media", "crop", "bleed", "trim", "art").
                // It returns a System.Drawing.Rectangle.
                Rectangle artBox = pageEditor.GetPageBoxSize(2, "art");

                // Prepare an object to serialize.
                var boxInfo = new
                {
                    PageNumber = 2,
                    BoxType = "ArtBox",
                    LowerLeftX = artBox.X,
                    LowerLeftY = artBox.Y,
                    UpperRightX = artBox.X + artBox.Width,
                    UpperRightY = artBox.Y + artBox.Height,
                    Width = artBox.Width,
                    Height = artBox.Height
                };

                // Serialize to JSON with indentation for readability.
                string json = JsonSerializer.Serialize(boxInfo, new JsonSerializerOptions { WriteIndented = true });

                // Write JSON to the output file.
                File.WriteAllText(outputJsonPath, json);
            }

            Console.WriteLine($"ArtBox of page 2 saved to '{outputJsonPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
