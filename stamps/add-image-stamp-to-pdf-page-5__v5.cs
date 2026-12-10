// Add Image Stamp to PDF Page 5
//
// Demonstrates loading a PDF, creating an ImageStamp with custom size, opacity, and rotation, and
// applying it to the fifth page before saving the document.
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

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 5 pages (1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document has fewer than 5 pages.");
                return;
            }

            // Create the ImageStamp and configure its appearance
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Height = 175,
                Width = 175,
                Opacity = 0.55,
                RotateAngle = 135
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