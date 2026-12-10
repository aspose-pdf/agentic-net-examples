// Add Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with alternative text, quality, and background
// settings, applying it to page 2, and saving the modified document.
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
        const string stampImagePath = "stamp.png";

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

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages (pages are 1‑based)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Document contains fewer than 2 pages.");
                return;
            }

            // Create the image stamp and configure its properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                AlternativeText = "Diagram",
                Quality = 85,
                Background = true
            };

            // Add the stamp to page 2
            doc.Pages[2].AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with image stamp to '{outputPath}'.");
    }
}