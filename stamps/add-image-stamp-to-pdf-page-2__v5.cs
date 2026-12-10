// Add Image Stamp to PDF Page 2
//
// Demonstrates loading a PDF with Aspose.Pdf, creating an ImageStamp with specific size, quality
// and background settings, adding it to the second page, and saving the result.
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
        const string outputPath = "output.pdf";
        const string stampImage = "stamp.png";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        if (!File.Exists(stampImage))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImage}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a page 2.");
                return;
            }

            // Create the ImageStamp and configure its properties
            ImageStamp imgStamp = new ImageStamp(stampImage)
            {
                Height     = 190,
                Width      = 190,
                Quality    = 80,
                Background = true
            };

            // Add the stamp to page 2 (pages are 1‑based)
            Page page2 = doc.Pages[2];
            page2.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp added and saved to '{outputPath}'.");
    }
}