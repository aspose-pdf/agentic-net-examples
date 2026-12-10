// Remove Image from PDF Page by Index
//
// Demonstrates loading a PDF with Aspose.Pdf, checking page and image counts, deleting a specific
// image (index 3) on page 9, and saving the updated document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 9 pages (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The PDF does not contain page 9.");
                return;
            }

            // Access page 9
            Page page = doc.Pages[9];

            // Ensure there are at least 3 images on the page
            if (page.Resources.Images.Count < 3)
            {
                Console.Error.WriteLine("Page 9 does not contain a third image.");
                return;
            }

            // Delete the image at index 3 (1‑based index)
            page.Resources.Images.Delete(3);

            // Save the modified PDF (no SaveOptions needed for PDF output)
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image at index 3 on page 9 removed. Saved to '{outputPath}'.");
    }
}