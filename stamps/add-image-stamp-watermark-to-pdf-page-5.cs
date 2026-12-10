// Add Image Stamp Watermark to PDF Page 5
//
// Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp with custom opacity, rotation
// angle, and alternative text, applying it to page 5, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampImagePath = "watermark.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 5 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            // Create an ImageStamp and configure its properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Opacity = 0.65,          // 65% opacity
                RotateAngle = 120,       // rotate 120 degrees
                AlternativeText = "Watermark"
            };

            // Add the stamp to page 5
            Page page5 = doc.Pages[5];
            page5.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Watermarked PDF saved to '{outputPath}'.");
    }
}