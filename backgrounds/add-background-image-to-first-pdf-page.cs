// Add Background Image to First PDF Page
//
// Shows how to place a full‑page background image on the first page of a newly created PDF document
// using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string backgroundImagePath = "background.jpg";
        const string outputPdfPath = "output.pdf";

        // Verify the background image exists
        if (!File.Exists(backgroundImagePath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundImagePath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a blank page (page numbers are 1‑based)
            doc.Pages.Add();

            // Prepare an ImageStamp for the background image
            ImageStamp bgStamp = new ImageStamp(backgroundImagePath)
            {
                // Place the image behind any existing page content
                Background = true,
                // Center the image on the page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center
            };

            // Resize the stamp to cover the entire page
            Page page = doc.Pages[1];
            bgStamp.Width  = page.PageInfo.Width;
            bgStamp.Height = page.PageInfo.Height;

            // Apply the background stamp to page 1
            page.AddStamp(bgStamp);

            // Save the document as a PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF with background image saved to '{outputPdfPath}'.");
    }
}