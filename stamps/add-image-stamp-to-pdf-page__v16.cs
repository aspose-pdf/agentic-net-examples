// Add Image Stamp to PDF Page
//
// Shows how to load a PDF, create an ImageStamp with specific quality and offsets, add it to the
// first page, and save the modified document.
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
        const string stampPath  = "stamp.png";
        const string outputPath = "output.pdf";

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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Create an ImageStamp from the image file
            ImageStamp stamp = new ImageStamp(stampPath)
            {
                // Set stamp properties as required
                Quality  = 40,   // Compression quality (0-100)
                XIndent  = 15,   // Horizontal offset from the left edge
                YIndent  = 25    // Vertical offset from the bottom edge
            };

            // Access the first page (1‑based indexing) and add the stamp
            Page page = doc.Pages[1];
            page.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp added and saved to '{outputPath}'.");
    }
}