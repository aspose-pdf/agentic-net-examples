// Add Image Overlay to PDF Page
//
// Loads a PDF, adds an image overlay to page 2 using an ImageStamp, and saves the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "source.pdf";
        const string overlayImgPath = "overlay.png";
        const string outputPdfPath  = "addedOverlay.pdf";

        // Verify input files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(overlayImgPath))
        {
            Console.Error.WriteLine($"Overlay image not found: {overlayImgPath}");
            return;
        }

        // Load the source PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 2 is accessed via index 2
            Page page = doc.Pages[2];

            // Create an ImageStamp for absolute positioning of the overlay image
            ImageStamp stamp = new ImageStamp(overlayImgPath)
            {
                // Position measured from the lower‑left corner of the page
                XIndent = 100, // distance from the left edge
                YIndent = 500, // distance from the bottom edge
                // Optional: keep original size or set explicit dimensions
                // Width  = 200,
                // Height = 200,
                // Ensure the stamp does not affect existing page content
                Background = false
            };

            // Add the stamp to the page
            page.AddStamp(stamp);

            // Save the modified document as PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Overlay added and saved to '{outputPdfPath}'.");
    }
}
