// Add Image Stamp to PDF Page
//
// Shows how to load a PDF, create an ImageStamp with specific height, width, opacity and rotation,
// place it on page 5, and save the updated document.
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
        const string stampPath  = "stamp.png"; // path to the image used for the stamp

        // Verify that required files exist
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
        using (Document pdfDoc = new Document(inputPath))
        {
            // Ensure the document has at least 5 pages
            if (pdfDoc.Pages.Count < 5)
            {
                Console.Error.WriteLine("The document has fewer than 5 pages.");
                return;
            }

            // Create the ImageStamp and configure its properties
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                Height       = 210,
                Width        = 210,
                Opacity      = 0.7,
                RotateAngle  = 180
            };

            // Page indexing in Aspose.Pdf is 1‑based; page 5 is accessed via Pages[5]
            Page targetPage = pdfDoc.Pages[5];
            targetPage.AddStamp(imgStamp); // Attach the stamp to the page

            // Save the modified PDF
            pdfDoc.Save(outputPath);
        }

        Console.WriteLine($"Stamp added to page 5 and saved as '{outputPath}'.");
    }
}