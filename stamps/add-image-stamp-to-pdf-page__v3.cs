// Add Image Stamp to PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with specific dimensions, placing it on page
// 2, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string stampPath  = "stamp.png";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an ImageStamp and set its dimensions
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                Width  = 150, // Width in points
                Height = 200  // Height in points
            };

            // Verify that page 2 exists (pages are 1‑based)
            if (doc.Pages.Count >= 2)
            {
                // Add the stamp to page 2
                doc.Pages[2].AddStamp(imgStamp);
            }
            else
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}