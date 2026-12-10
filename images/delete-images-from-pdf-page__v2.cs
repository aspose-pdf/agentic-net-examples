// Delete Specific Images from a PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, accessing page 2, removing images at given indexes,
// and saving the cleaned document.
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
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that the document has at least two pages (1‑based indexing)
            if (doc.Pages.Count < 2)
            {
                Console.Error.WriteLine("The PDF does not contain a second page.");
                return;
            }

            // Get page 2 (Aspose.Pdf uses 1‑based page indexing)
            Page page = doc.Pages[2];

            // Delete images with indexes 0 and 1.
            // Delete the higher index first to keep the lower index valid.
            if (page.Resources.Images.Count > 1)
            {
                page.Resources.Images.Delete(1); // delete image originally at index 1
                page.Resources.Images.Delete(0); // delete image originally at index 0
            }
            else
            {
                Console.Error.WriteLine("Page 2 does not contain enough images to delete.");
            }

            // Save the cleaned PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}