// Add Image Stamp to Page 4 of PDF
//
// Demonstrates loading a PDF, creating an ImageStamp with specific offsets and opacity, applying it
// to the fourth page, and saving the result.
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

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 4 pages
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The PDF has fewer than 4 pages.");
                return;
            }

            // Get page 4 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[4];

            // Create the image stamp and configure its appearance
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                XIndent = 5,          // horizontal offset from the left edge
                YIndent = 5,          // vertical offset from the bottom edge
                Opacity = 0.4f        // 40% opacity
            };

            // Apply the stamp to the selected page
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Stamp added to page 4 and saved as '{outputPath}'.");
    }
}