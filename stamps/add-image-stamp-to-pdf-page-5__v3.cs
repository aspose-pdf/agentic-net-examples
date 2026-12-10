// Add Image Stamp to PDF Page 5
//
// Demonstrates loading a PDF, creating an ImageStamp with specific size, opacity, and rotation,
// adding it to page 5, and saving the result.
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

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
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
            // Ensure the document has at least 5 pages (1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Create an ImageStamp and configure its properties
            ImageStamp imgStamp = new ImageStamp(stampImage)
            {
                Height        = 160,   // Height in points
                Width         = 160,   // Width in points
                Opacity       = 0.45,  // Semi‑transparent
                RotateAngle   = 75     // Rotation in degrees
            };

            // Add the stamp to page 5 (pages are 1‑based)
            Page page5 = doc.Pages[5];
            page5.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added to page 5 and saved as '{outputPath}'.");
    }
}