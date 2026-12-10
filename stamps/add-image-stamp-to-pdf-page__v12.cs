// Add Image Stamp to PDF Page with Opacity and Rotation
//
// Demonstrates loading a PDF, creating an ImageStamp with 20% opacity and a 90° rotation, adding it
// to page 5, and saving the result.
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
        const string stampPath  = "signature.png"; // image to use as stamp
        const string outputPath = "output.pdf";

        // Verify required files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(stampPath))
        {
            Console.Error.WriteLine($"Stamp image not found: {stampPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Create an ImageStamp from the image file
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                // Set required properties
                Opacity      = 0.2,   // 20% opacity
                RotateAngle  = 90,    // rotate 90 degrees
                AlternativeText = "Signature"
            };

            // Add the stamp to page 5 (Aspose.Pdf uses 1‑based indexing)
            Page page5 = doc.Pages[5];
            page5.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF saved with stamp to '{outputPath}'.");
    }
}