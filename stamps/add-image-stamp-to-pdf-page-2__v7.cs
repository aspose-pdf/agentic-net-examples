// Add Image Stamp to PDF Page 2
//
// Demonstrates loading a PDF, creating an ImageStamp with specific offsets, quality and background
// settings, applying it to the second page, and saving the result.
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

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least two pages (1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Document has fewer than 2 pages.");
                return;
            }

            // Create and configure the ImageStamp
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                XIndent = 20,
                YIndent = 30,
                Quality = 45,
                Background = true
            };

            // Add the stamp to page 2
            Page page2 = doc.Pages[2];
            page2.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved stamped PDF to '{outputPath}'.");
    }
}