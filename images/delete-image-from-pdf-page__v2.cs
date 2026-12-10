// Delete Image by Index from PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, verifying page and image counts, removing the image
// at index 5 on page 3, and saving the modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Images), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based indexing for pages
            if (doc.Pages.Count < 3)
            {
                Console.Error.WriteLine("The document has fewer than 3 pages.");
                return;
            }

            Page page = doc.Pages[3]; // page 3

            // XImageCollection is also 1‑based
            if (page.Resources.Images.Count < 5)
            {
                Console.Error.WriteLine("Page 3 contains fewer than 5 images.");
                return;
            }

            // Delete the image with index 5
            page.Resources.Images.Delete(5);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}