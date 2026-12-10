// Add Rotated Image Stamp to a PDF Page
//
// Demonstrates loading a PDF, creating an ImageStamp with alternative text and a 120° rotation,
// adding it to page 4, and saving the result.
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
        const string stampImage = "stamp.png"; // path to the image used for the stamp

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
            // Ensure the document has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            // Create an ImageStamp from the image file
            ImageStamp stamp = new ImageStamp(stampImage)
            {
                // Set the alternate text for accessibility
                AlternativeText = "Draft",
                // Rotate the stamp 120 degrees
                RotateAngle = 120
            };

            // Add the stamp to page 4
            Page page = doc.Pages[4];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp added and saved to '{outputPath}'.");
    }
}