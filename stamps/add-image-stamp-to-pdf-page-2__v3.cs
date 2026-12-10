// Add Image Stamp to PDF Page 2
//
// Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp with specific height, width,
// quality, and background settings, adding it to the second page, and saving the modified document.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 2 exists (pages are 1‑based)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a second page.");
                return;
            }

            // Create an ImageStamp with the required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Height = 220,
                Width = 220,
                Quality = 75,
                Background = false
            };

            // Add the stamp to page 2
            Page page = doc.Pages[2];
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}