// Add Image Stamp to Specific PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with custom position, size, and opacity,
// applying it to page 3, and saving the modified document.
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
            // Verify the document has at least three pages (1‑based indexing)
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("Document has fewer than 3 pages.");
                return;
            }

            // Create ImageStamp and configure its appearance
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                XIndent = 10,
                YIndent = 20,
                Height = 150,
                Width = 150,
                Opacity = 0.7f
            };

            // Add the stamp to page 3
            Page page = doc.Pages[3];
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}