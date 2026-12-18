// Add Unique Background Images to PDF Pages
//
// Shows how to create a PDF, add five pages, and set a different background image on each page
// using Aspose.Pdf's ImageStamp.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths to background images – replace with actual file locations
        string[] backgroundImages = new string[]
        {
            "bg1.jpg",
            "bg2.jpg",
            "bg3.jpg",
            "bg4.jpg",
            "bg5.jpg"
        };

        // Verify that all image files exist before proceeding
        foreach (string imgPath in backgroundImages)
        {
            if (!File.Exists(imgPath))
            {
                Console.Error.WriteLine($"Image not found: {imgPath}");
                return;
            }
        }

        // Create a new PDF document inside a using block for deterministic disposal
        using (Document doc = new Document())
        {
            // Add five pages and set a unique background image on each page
            for (int i = 0; i < 5; i++)
            {
                // Add a new blank page
                Page page = doc.Pages.Add();

                // Create an ImageStamp for the background image
                ImageStamp bgStamp = new ImageStamp(backgroundImages[i])
                {
                    // Mark the stamp as a background so it appears behind page content
                    Background = true,
                    // Stretch the image to fill the entire page
                    Width = page.PageInfo.Width,
                    Height = page.PageInfo.Height,
                    XIndent = 0,
                    YIndent = 0
                };

                // Apply the stamp to the current page (must be called per page)
                page.AddStamp(bgStamp);
            }

            // Save the resulting PDF
            string outputPath = "output.pdf";
            doc.Save(outputPath);
            Console.WriteLine($"PDF saved to '{outputPath}'.");
        }
    }
}
