// Add Image Stamp to Specific PDF Page
//
// Shows how to load a PDF, create an ImageStamp with quality 80 and background rendering, apply it
// to page 4, and save the modified document.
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

        // Verify that the source PDF and stamp image exist.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing).
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document contains fewer than 4 pages.");
                return;
            }

            // Create an ImageStamp, set required properties, and add it to page 4.
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                Quality    = 80,   // JPEG quality (0‑100)
                Background = true  // Render stamp behind existing page content
            };

            // Add the stamp to the fourth page.
            doc.Pages[4].AddStamp(imgStamp);

            // Save the modified PDF.
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp applied and saved to '{outputPath}'.");
    }
}