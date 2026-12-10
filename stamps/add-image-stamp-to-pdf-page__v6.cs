// Add Image Stamp to a Specific PDF Page
//
// Shows how to load a PDF, create an ImageStamp with custom dimensions and offsets, place it on
// page 2, and save the updated document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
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
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Create the image stamp and set its properties
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                XIndent = 5,
                YIndent = 15,
                Height  = 120,
                Width   = 120
            };

            // Add the stamp to page 2 (pages are 1‑based)
            Page page2 = doc.Pages[2];
            page2.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added to page 2 and saved as '{outputPath}'.");
    }
}