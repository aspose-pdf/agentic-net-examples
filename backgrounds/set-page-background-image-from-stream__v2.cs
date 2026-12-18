// Add Background Image to PDF Page from Stream
//
// Demonstrates how to create a PDF, add a page, and set a background image using an image stream
// with Aspose.Pdf. The image is applied as a background stamp that covers the entire page.
//
// Aspose.PDF for .NET 26.12.0 example (Backgrounds), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input image file (can be any supported format: jpg, png, etc.)
        const string imagePath = "background.jpg";
        // Output PDF file
        const string outputPath = "output.pdf";

        // Verify that the image file exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Create a new PDF document and ensure deterministic disposal
        using (Document doc = new Document())
        {
            // Add a single blank page (pages are 1‑based)
            doc.Pages.Add();
            // Retrieve the newly added page
            Page page = doc.Pages[1];

            // Open the image as a stream and create an ImageStamp
            using (FileStream imgStream = File.OpenRead(imagePath))
            {
                ImageStamp bgStamp = new ImageStamp(imgStream)
                {
                    // Mark the stamp as a background so it appears behind page content
                    Background = true,
                    // Resize the stamp to cover the whole page
                    Width = page.PageInfo.Width,
                    Height = page.PageInfo.Height,
                    // Ensure the stamp starts at the page origin
                    XIndent = 0,
                    YIndent = 0
                };

                // Apply the background image to the page
                page.AddStamp(bgStamp);
            }

            // Save the PDF to the specified output path
            doc.Save(outputPath);
        }

        Console.WriteLine($"PDF created with background image: {outputPath}");
    }
}
