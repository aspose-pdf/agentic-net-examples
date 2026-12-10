// Replace Image on a Specific PDF Page
//
// Demonstrates how to load a PDF with Aspose.Pdf, locate a page, replace an image at a given index,
// and save the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePdfPath = "source.pdf";
        const string newImagePath = "newImgB.jpg";
        const string outputPdfPath = "page3replaced.pdf";
        const int targetPageIndex = 3; // pages are 1‑based
        const int imageIndex = 1;      // zero‑based index within the image collection

        if (!File.Exists(sourcePdfPath))
        {
            Console.Error.WriteLine($"Source PDF not found: {sourcePdfPath}");
            return;
        }

        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newImagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (var doc = new Document(sourcePdfPath))
        {
            // Ensure the requested page exists
            if (targetPageIndex < 1 || targetPageIndex > doc.Pages.Count)
            {
                Console.Error.WriteLine($"Page {targetPageIndex} does not exist. Document has {doc.Pages.Count} pages.");
                return;
            }

            // Get the target page (1‑based indexing)
            Page page = doc.Pages[targetPageIndex];

            // Access the image collection on the page
            XImageCollection images = page.Resources.Images;

            // Verify the image index is valid
            if (imageIndex < 0 || imageIndex >= images.Count)
            {
                Console.Error.WriteLine($"Image index {imageIndex} is out of range. Page contains {images.Count} images.");
                return;
            }

            // Replace the existing image at the specified index using the collection's Replace method
            using (FileStream imgStream = File.OpenRead(newImagePath))
            {
                images.Replace(imageIndex, imgStream);
            }

            // Save the modified document
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image at index {imageIndex} on page {targetPageIndex} replaced successfully.");
        Console.WriteLine($"Saved as: {outputPdfPath}");
    }
}
