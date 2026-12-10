// Replace Image on Specific PDF Page
//
// Shows how to load a PDF, access page 2, replace its first image with a new PNG file, and save the
// modified document.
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
        const string newImagePath  = "newImgA.png";
        const string outputPdfPath = "page2replaced.pdf";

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

        // Load the PDF document inside a using block for deterministic disposal.
        using (Document doc = new Document(sourcePdfPath))
        {
            // Aspose.Pdf uses 1‑based page indexing.
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The document does not contain a page 2.");
                return;
            }

            Page page = doc.Pages[2];

            // Ensure the page actually contains images.
            if (page.Resources.Images.Count == 0)
            {
                Console.Error.WriteLine("No images found on page 2.");
                return;
            }

            // Replace the first image (index 1 because the collection is 1‑based).
            using (FileStream imgStream = File.OpenRead(newImagePath))
            {
                page.Resources.Images.Replace(1, imgStream);
            }

            // Save the modified document as PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image on page 2 replaced and saved to '{outputPdfPath}'.");
    }
}
