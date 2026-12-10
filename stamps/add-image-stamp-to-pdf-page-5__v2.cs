// Add Image Stamp to PDF Page 5
//
// Demonstrates loading a PDF, creating an ImageStamp with specific size, opacity and rotation,
// placing it on page 5, and saving the modified document.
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
        const string stampPath  = "stamp.png";

        // Verify files exist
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
                Console.Error.WriteLine("The PDF has fewer than 5 pages.");
                return;
            }

            // Create an ImageStamp and configure its appearance
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                Height      = 140,
                Width       = 140,
                Opacity     = 0.75,
                RotateAngle = 45
            };

            // Add the stamp to page 5 (Aspose.Pdf uses 1‑based indexing)
            Page page5 = doc.Pages[5];
            page5.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added to page 5 and saved as '{outputPath}'.");
    }
}