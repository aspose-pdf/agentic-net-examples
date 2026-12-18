// Add Background Image to First Three PDF Pages
//
// Demonstrates how to attach an image as a background to the first three pages of a PDF document
// and save the modified file using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";      // source PDF (5 pages)
        const string outputPdfPath  = "output.pdf";     // result PDF
        const string backgroundPath = "background.jpg"; // image to use as background

        // Verify required files exist
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(backgroundPath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdfPath))
        {
            // Determine how many pages we can process (first three or fewer if the doc is shorter)
            int pagesToProcess = Math.Min(3, doc.Pages.Count);

            // Iterate using 1‑based page indexing (Aspose.Pdf requirement)
            for (int i = 1; i <= pagesToProcess; i++)
            {
                Page page = doc.Pages[i];

                // Create an ImageStamp for the background image
                ImageStamp bgStamp = new ImageStamp(backgroundPath)
                {
                    // Mark the stamp as a background so it appears behind existing content
                    Background = true,

                    // Align the image to fill the whole page
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment   = VerticalAlignment.Center,

                    // Size the stamp to match the page dimensions
                    Width  = page.PageInfo.Width,
                    Height = page.PageInfo.Height
                };

                // Apply the stamp to the current page
                page.AddStamp(bgStamp);
            }

            // Save the modified PDF (still inside the using block)
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Background image applied to first three pages. Saved as '{outputPdfPath}'.");
    }
}