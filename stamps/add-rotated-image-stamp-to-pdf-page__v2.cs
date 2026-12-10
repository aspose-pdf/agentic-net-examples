// Add Rotated Image Stamp to PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with rotation, opacity, and quality settings,
// and applying it to page 5 before saving the document.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document contains fewer than 5 pages.");
                return;
            }

            // Create the image stamp with the required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                RotateAngle = 270,   // rotate 270 degrees
                Opacity = 0.9,       // 90% opacity
                Quality = 100        // maximum quality
            };

            // Add the stamp to page 5
            Page page = doc.Pages[5];
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added to page 5 and saved as '{outputPath}'.");
    }
}