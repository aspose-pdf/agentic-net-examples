// Add Image Stamp to PDF Page with Quality and Background
//
// Demonstrates loading a PDF, creating an ImageStamp with specific quality, indentation and
// background settings, applying it to the second page, and saving the result.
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

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Create an ImageStamp with the required properties
            ImageStamp imgStamp = new ImageStamp(stampImagePath)
            {
                Quality = 50,      // Compression quality (0‑100)
                XIndent = 40,      // Horizontal offset from the left edge
                YIndent = 40,      // Vertical offset from the bottom edge
                Background = true  // Stamp appears behind existing page content
            };

            // Add the stamp to page 2
            Page page2 = doc.Pages[2];
            page2.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added and saved to '{outputPath}'.");
    }
}