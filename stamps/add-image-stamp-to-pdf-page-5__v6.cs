// Add Image Stamp to PDF Page 5 with Custom Quality and Opacity
//
// Demonstrates loading a PDF, creating an ImageStamp with specific quality, opacity, and indents,
// adding it to page 5, and saving the result using Aspose.Pdf.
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

        // Load PDF with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify the document has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Document has fewer than 5 pages.");
                return;
            }

            // Create the ImageStamp and set required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Quality = 95,      // JPEG quality (0‑100)
                Opacity = 0.2,     // 20% opacity
                XIndent = 25,      // distance from left edge
                YIndent = 25       // distance from bottom edge
            };

            // Add the stamp to page 5
            Page page5 = doc.Pages[5];
            page5.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added and saved to '{outputPath}'.");
    }
}