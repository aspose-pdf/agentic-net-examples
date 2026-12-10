// Add Image Stamp to PDF Page with Opacity and Rotation
//
// Demonstrates loading a PDF, creating an ImageStamp with 85% opacity, a 200° rotation and
// alternative text, adding it to page 5, and saving the modified document.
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
            // Verify that page 5 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Create an ImageStamp with the required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Opacity = 0.85,          // 85% opacity
                RotateAngle = 200,       // rotate 200 degrees
                AlternativeText = "Signature" // alt text for accessibility
            };

            // Add the stamp to page 5
            Page page = doc.Pages[5];
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}