// Resize PDF Page Width and Add Image Overlay
//
// Demonstrates how to change the width of a specific PDF page and overlay an image on that page
// using Aspose.Pdf, then save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath   = "source.pdf";
        const string overlayPath = "overlay.png";
        const string outputPath  = "page2Sized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPath}");
            return;
        }
        if (!File.Exists(overlayPath))
        {
            Console.Error.WriteLine($"Overlay image not found: {overlayPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least two pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Access page 2
            Page page2 = doc.Pages[2];

            // Set the page width to 600 points (height remains unchanged)
            page2.PageInfo.Width = 600;

            // Create an image stamp for the overlay image
            ImageStamp stamp = new ImageStamp(overlayPath)
            {
                // Make the stamp cover the entire page area
                Width = page2.PageInfo.Width,
                Height = page2.PageInfo.Height,
                Background = false,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Add the stamp to page 2
            page2.AddStamp(stamp);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}