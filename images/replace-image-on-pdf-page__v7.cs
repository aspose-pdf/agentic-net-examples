// Replace Image on PDF Page with JPEG
//
// Demonstrates loading a PDF with Aspose.Pdf, locating a specific image on a given page, replacing
// it with a JPEG file, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "input.pdf";
        const string outputPdfPath = "output.pdf";
        const string newImagePath = "newImage.jpg";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(newImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {newImagePath}");
            return;
        }

        // Load the PDF document
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            const int targetPageNumber = 10; // pages are 1‑based
            if (targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"PDF has only {pdfDoc.Pages.Count} pages; page {targetPageNumber} is out of range.");
                return;
            }

            Page page = pdfDoc.Pages[targetPageNumber];

            const int imageIndexToReplace = 2; // 1‑based index in XImageCollection
            if (page.Resources.Images.Count < imageIndexToReplace)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} contains only {page.Resources.Images.Count} images; cannot replace image #{imageIndexToReplace}.");
                return;
            }

            // Replace the existing image with the new JPEG file
            using (FileStream imgStream = File.OpenRead(newImagePath))
            {
                // XImageCollection.Replace replaces the image at the given 1‑based index
                page.Resources.Images.Replace(imageIndexToReplace, imgStream);
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image #{2} on page {10} replaced and saved to '{outputPdfPath}'.");
    }
}
