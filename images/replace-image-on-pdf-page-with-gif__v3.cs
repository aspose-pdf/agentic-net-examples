// Replace Image on PDF Page with GIF
//
// Demonstrates loading a PDF with Aspose.Pdf, locating a specific image on a given page, replacing
// it with a GIF file, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath   = "input.pdf";
        const string outputPdfPath  = "output.pdf";
        const string replacementGif = "replacement.gif";

        // Verify that the required files exist.
        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }
        if (!File.Exists(replacementGif))
        {
            Console.Error.WriteLine($"Replacement GIF not found: {replacementGif}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal.
        using (Document doc = new Document(inputPdfPath))
        {
            const int pageNumber = 8;   // Pages are 1‑based.
            const int imageIndex = 5;   // Images collection is also 1‑based.

            // Ensure the requested page exists.
            if (doc.Pages.Count < pageNumber)
            {
                Console.Error.WriteLine($"PDF contains only {doc.Pages.Count} pages; page {pageNumber} is out of range.");
                return;
            }

            Page page = doc.Pages[pageNumber];

            // Ensure the requested image index exists on the page.
            if (page.Resources.Images.Count < imageIndex)
            {
                Console.Error.WriteLine($"Page {pageNumber} contains only {page.Resources.Images.Count} images; image index {imageIndex} is out of range.");
                return;
            }

            // Replace the image at the specified index with the new GIF.
            // XImageCollection is read‑only; use its Replace method.
            using (FileStream imgStream = File.OpenRead(replacementGif))
            {
                page.Resources.Images.Replace(imageIndex, imgStream);
            }

            // Save the modified PDF.
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image at index 5 on page 8 replaced successfully. Saved to '{outputPdfPath}'.");
    }
}
