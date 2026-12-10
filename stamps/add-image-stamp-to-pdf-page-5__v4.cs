// Add Image Stamp to PDF Page 5
//
// Demonstrates loading a PDF, creating an ImageStamp with custom position, opacity and rotation,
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";
        const string stampImagePath = "stamp.png";

        // Verify required files exist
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
            // Ensure the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document has fewer than 5 pages.");
                return;
            }

            // Create the ImageStamp and set required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                XIndent = 55,          // horizontal offset from the left edge
                YIndent = 65,          // vertical offset from the bottom edge
                Opacity = 0.9,         // semi‑transparent
                RotateAngle = 45       // rotate 45 degrees clockwise
            };

            // Add the stamp to page 5
            Page page5 = doc.Pages[5];
            page5.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp added and saved to '{outputPath}'.");
    }
}