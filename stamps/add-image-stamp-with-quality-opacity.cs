// Add Image Stamp with Quality and Opacity to PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with specific quality and opacity settings,
// applying it to page 5, and saving the result.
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
        const string stampImagePath = "stamp.png";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampImagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampImagePath}");
            return;
        }

        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 5 pages (1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document contains fewer than 5 pages.");
                return;
            }

            // Create the image stamp with desired quality and opacity
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Quality = 30,   // 0‑100 range
                Opacity = 0.3   // 0.0 (transparent) to 1.0 (opaque)
            };

            // Add the stamp to page 5
            Page page = doc.Pages[5];
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}