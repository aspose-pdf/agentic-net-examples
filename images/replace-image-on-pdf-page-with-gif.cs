// Replace Image on PDF Page with GIF
//
// Demonstrates loading a PDF with Aspose.Pdf, removing an existing image on a specific page,
// inserting a GIF image, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath  = "input.pdf";   // source PDF
        const string outputPdfPath = "output.pdf";  // result PDF
        const string newImagePath  = "replacement.gif"; // GIF to insert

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

        // Load the PDF inside a using block for deterministic disposal
        using (Document pdfDoc = new Document(inputPdfPath))
        {
            // Aspose.Pdf uses 1‑based indexing for pages
            const int targetPageNumber = 6;
            if (pdfDoc.Pages.Count < targetPageNumber)
            {
                Console.Error.WriteLine($"PDF has only {pdfDoc.Pages.Count} pages; page {targetPageNumber} is unavailable.");
                return;
            }

            Page page = pdfDoc.Pages[targetPageNumber];

            // Ensure the page contains at least one image
            if (page.Resources.Images.Count == 0)
            {
                Console.Error.WriteLine($"Page {targetPageNumber} contains no images to replace.");
                return;
            }

            // Remove the first image (index 1) from the page's image collection
            page.Resources.Images.Delete(1);

            // Add the new GIF image to the page's image collection
            using (FileStream imgStream = File.OpenRead(newImagePath))
            {
                page.Resources.Images.Add(imgStream);
            }

            // Save the modified PDF
            pdfDoc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image replaced and PDF saved to '{outputPdfPath}'.");
    }
}