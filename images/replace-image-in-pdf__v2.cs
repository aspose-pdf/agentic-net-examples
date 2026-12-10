// Replace Image in PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, replacing an image at a specific index on the first
// page, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdfPath = "source.pdf";
        const string outputPdfPath = "replaced1.pdf";
        const string replacementImagePath = "replacement1.png";

        if (!File.Exists(inputPdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdfPath}");
            return;
        }

        if (!File.Exists(replacementImagePath))
        {
            Console.Error.WriteLine($"Replacement image not found: {replacementImagePath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (var doc = new Document(inputPdfPath))
        {
            // Ensure the document has at least one page (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 1)
            {
                Console.Error.WriteLine("The PDF contains no pages.");
                return;
            }

            // Access the first page
            Page page = doc.Pages[1];

            // Ensure the page contains at least one image
            if (page.Resources.Images.Count < 1)
            {
                Console.Error.WriteLine("No images found on the first page.");
                return;
            }

            // Replace the first image (index 1) using the Replace method which accepts a stream.
            using (FileStream imgStream = File.OpenRead(replacementImagePath))
            {
                page.Resources.Images.Replace(1, imgStream);
            }

            // Save the modified PDF
            doc.Save(outputPdfPath);
        }

        Console.WriteLine($"Image replaced and saved to '{outputPdfPath}'.");
    }
}
