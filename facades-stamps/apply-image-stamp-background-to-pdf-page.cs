// Apply Image Stamp as Background to PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, add an image stamp as a background on page 2, and save
// the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades stamps), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Drawing;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string imagePath     = "stamp.png";

        // Verify that required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Stamp image not found: {imagePath}");
            return;
        }

        try
        {
            // Load the PDF document (core API)
            Document pdfDocument = new Document(inputPdfPath);

            // Ensure the document has at least two pages
            if (pdfDocument.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a page 2 to stamp.");
                return;
            }

            // Create an image stamp (core API) and configure it as a background stamp
            ImageStamp imgStamp = new ImageStamp(imagePath)
            {
                Background = true,                     // place behind existing content
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center
            };

            // Apply the stamp only to page 2 (pages are 1‑based in Aspose.Pdf)
            pdfDocument.Pages[2].AddStamp(imgStamp);

            // Save the modified PDF
            pdfDocument.Save(outputPdfPath);

            Console.WriteLine($"Image stamp applied to page 2 and saved as '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
