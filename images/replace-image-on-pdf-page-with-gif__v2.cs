// Replace Image on PDF Page with GIF
//
// Shows how to load a PDF using Aspose.Pdf, locate a specific image on a given page, replace it
// with a GIF file, and save the modified document.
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
        const string newImagePath = "replacement.gif";

        // Verify files exist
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

        // Load the PDF
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            const int targetPageNumber = 5;   // 1‑based page index
            const int targetImageIndex = 4;   // 1‑based image index on the page

            // Validate page existence
            if (targetPageNumber > pdfDoc.Pages.Count)
            {
                Console.Error.WriteLine($"PDF has only {pdfDoc.Pages.Count} pages; page {targetPageNumber} is out of range.");
                return;
            }

            Page page = pdfDoc.Pages[targetPageNumber];

            // Validate image collection size
            if (targetImageIndex > page.Resources.Images.Count)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} contains only {page.Resources.Images.Count} images; image index {targetImageIndex} is out of range.");
                return;
            }

            // Replace the image using the XImageCollection.Replace method (the indexer is read‑only)
            using (FileStream imgStream = File.OpenRead(newImagePath))
            {
                page.Resources.Images.Replace(targetImageIndex, imgStream);
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image replaced and PDF saved to '{outputPdfPath}'.");
    }
}
