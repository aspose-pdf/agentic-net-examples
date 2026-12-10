// Add Stencil Mask to PDF Image
//
// Demonstrates loading a PDF, locating the first image on the first page, applying a stencil mask
// with AddStencilMask, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Text; // required for Font, if needed elsewhere

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least one page
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF does not contain any pages.");
                return;
            }

            // Access the first page (Aspose.Pdf uses 1‑based indexing)
            Page page = doc.Pages[1];

            // Verify that the page contains images
            if (page.Resources.Images.Count == 0)
            {
                Console.Error.WriteLine("No images found on the first page.");
                return;
            }

            // Retrieve the first image on the page
            XImage firstImage = null;
            foreach (XImage img in page.Resources.Images)
            {
                firstImage = img;
                break; // we only need the first image
            }

            if (firstImage != null)
            {
                // Create a simple 1x1 PNG mask (black pixel) in memory.
                // This mask is used only to demonstrate the AddStencilMask API.
                // The PNG data is a base‑64 encoded 1x1 black pixel image.
                const string base64Mask = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+XK6cAAAAASUVORK5CYII=";
                byte[] maskBytes = Convert.FromBase64String(base64Mask);

                using (var maskStream = new MemoryStream(maskBytes))
                {
                    // The AddStencilMask overload expects a Stream containing the mask image.
                    firstImage.AddStencilMask(maskStream);
                }

                Console.WriteLine("Stencil mask applied to the image.");
            }
            else
            {
                Console.Error.WriteLine("Failed to retrieve the image.");
                return;
            }

            // Save the modified PDF
            doc.Save(outputPath);
            Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
        }
    }
}
