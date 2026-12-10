// Add Image Stamp to All PDF Pages
//
// Shows how to load a PDF, create an ImageStamp, apply it to every page, and save the resulting
// stamped PDF.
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
        const string inputPath  = "brochure.pdf";
        const string stampPath  = "stamp.png";
        const string outputPath = "brochure_stamped.pdf";

        // Verify required files exist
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

        try
        {
            // Create an ImageStamp – this is the visual element to be placed on each page
            ImageStamp imgStamp = new ImageStamp(stampPath)
            {
                // Position the stamp (lower‑left corner) – adjust as needed
                // Coordinates are in points (1/72 inch). Here we place it 50 pts from left and bottom.
                XIndent = 50,
                YIndent = 50,
                // Opacity (0.0 – 1.0)
                Opacity = 0.8f,
                // Ensure the stamp is drawn on top of page content
                Background = false
            };

            // Load the PDF document
            Document pdfDoc = new Document(inputPath);

            // Add the image stamp to every page
            foreach (Page page in pdfDoc.Pages)
            {
                page.AddStamp(imgStamp);
            }

            // Save the stamped PDF
            pdfDoc.Save(outputPath);

            Console.WriteLine($"Stamped PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
