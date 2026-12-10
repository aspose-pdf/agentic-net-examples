// Add Rotated Image Stamp to PDF Page 4
//
// Loads a PDF, creates an ImageStamp from a PNG, rotates it 270 degrees, sets it as a background,
// adds it to page 4, and saves the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // not required for ImageStamp but harmless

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

            // Create the ImageStamp and configure its properties
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                RotateAngle = 270,   // Rotate 270 degrees
                Background  = true   // Draw behind existing page content
            };

            // Add the stamp to page 4 (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[4];
            page.AddStamp(imgStamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image stamp applied to page 4 and saved as '{outputPath}'.");
    }
}