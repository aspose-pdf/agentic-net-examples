// Add Background Image to First Page and Insert Blank Page
//
// Creates a PDF, applies a background image to the first page using an ImageStamp, adds a second
// blank page, and saves the document.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string backgroundImagePath = "background.jpg"; // ensure this file exists
        const string outputPdfPath = "result.pdf";

        // Verify the background image exists
        if (!File.Exists(backgroundImagePath))
        {
            Console.Error.WriteLine($"Background image not found: {backgroundImagePath}");
            return;
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // -------------------------------------------------
            // Add the first page (page index 1) and set a background image
            // -------------------------------------------------
            Page firstPage = doc.Pages.Add(); // adds a new page at the end (page 1)

            // Create an ImageStamp for the background image
            ImageStamp bgStamp = new ImageStamp(backgroundImagePath)
            {
                // Set the stamp to appear behind existing page content
                Background = true,

                // Stretch the image to fill the entire page
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment   = VerticalAlignment.Center,
                // Optionally, scale to page size
                Width  = firstPage.PageInfo.Width,
                Height = firstPage.PageInfo.Height
            };

            // Add the background stamp to the first page
            firstPage.AddStamp(bgStamp);

            // -------------------------------------------------
            // Add a second blank page (no background)
            // -------------------------------------------------
            doc.Pages.Add(); // adds a new blank page (page 2)

            // -------------------------------------------------
            // Save the resulting PDF
            // -------------------------------------------------
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"PDF saved to '{outputPdfPath}'.");
    }
}