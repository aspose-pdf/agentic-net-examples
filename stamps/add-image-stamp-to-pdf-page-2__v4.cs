// Add Image Stamp to PDF Page 2
//
// Demonstrates loading a PDF, creating an ImageStamp with alternative text, quality, and background
// settings, adding it to the second page, and saving the result.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least two pages
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            // Create an ImageStamp from an image file (replace with your image path)
            const string imagePath = "diagram.png";
            if (!File.Exists(imagePath))
            {
                Console.Error.WriteLine($"Image not found: {imagePath}");
                return;
            }

            ImageStamp imgStamp = new ImageStamp(imagePath)
            {
                // Set the required properties
                AlternativeText = "Diagram",
                Quality         = 65,
                Background      = true
            };

            // Add the stamp to page 2 (pages are 1‑based)
            Page page2 = doc.Pages[2];
            page2.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp added and saved to '{outputPath}'.");
    }
}