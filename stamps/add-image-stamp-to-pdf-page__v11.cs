// Add Image Stamp to PDF Page
//
// Shows how to load a PDF, create an ImageStamp with specific X/Y indents, quality, and background
// settings, apply it to page 2, and save the modified document.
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
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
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
            // Ensure the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF contains fewer than 2 pages.");
                return;
            }

            // Create the ImageStamp with the required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                XIndent = 15,      // horizontal offset from the left edge
                YIndent = 35,      // vertical offset from the bottom edge
                Quality = 55,      // compression quality (0‑100)
                Background = false // stamp appears in front of page content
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