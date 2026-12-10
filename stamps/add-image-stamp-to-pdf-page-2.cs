// Add Image Stamp to PDF Page 2
//
// Demonstrates loading a PDF, creating an ImageStamp with specific offsets and a 180° rotation,
// applying it to the second page, and saving the result.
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
        const string stampPath = "stamp.png";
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
            // Verify that page 2 exists (pages are 1‑based)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document has fewer than 2 pages.");
                return;
            }

            // Create an ImageStamp and set its position and rotation
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                XIndent = 30,      // horizontal offset from the left edge
                YIndent = 40,      // vertical offset from the bottom edge
                RotateAngle = 180  // rotate the stamp 180 degrees
            };

            // Add the stamp to page 2
            Page page2 = doc.Pages[2];
            page2.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
    }
}