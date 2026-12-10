// Replace Image on PDF Page with PNG
//
// Demonstrates loading a PDF with Aspose.Pdf, locating a specific image on a given page, replacing
// it with a PNG file, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf = "input.pdf";
        const string outputPdf = "output.pdf";
        const string newImagePath = "newImage.png";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newImagePath}");
            return;
        }

        // Load the PDF document inside a using block for deterministic disposal
        using (Document doc = new Document(inputPdf))
        {
            // Verify that page 4 exists (Aspose.Pdf uses 1‑based page indexing)
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The PDF has fewer than 4 pages.");
                return;
            }

            Page page = doc.Pages[4];

            // Verify that the page contains at least two images
            if (page.Resources.Images.Count < 2)
            {
                Console.Error.WriteLine("Page 4 contains fewer than 2 images.");
                return;
            }

            // Replace the image at index 2 (image collections are 1‑based)
            using (FileStream imgStream = File.OpenRead(newImagePath))
            {
                // XImageCollection provides a Replace method; the index is 1‑based.
                page.Resources.Images.Replace(2, imgStream);
            }

            // Save the updated PDF
            doc.Save(outputPdf);
        }

        Console.WriteLine($"Image replaced and PDF saved to '{outputPdf}'.");
    }
}
