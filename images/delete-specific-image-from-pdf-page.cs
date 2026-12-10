// Delete Specific Image from PDF Page
//
// Shows how to load a PDF with Aspose.Pdf, verify that page 12 and at least five images exist,
// delete the fifth image on that page, and save the updated document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Verify that page 12 exists (Aspose.Pdf uses 1‑based indexing)
            if (doc.Pages.Count < 12)
            {
                Console.Error.WriteLine("The document has fewer than 12 pages.");
                return;
            }

            Page page = doc.Pages[12];

            // Verify that the page contains at least 5 images
            if (page.Resources.Images.Count < 5)
            {
                Console.Error.WriteLine("Page 12 contains fewer than 5 images.");
                return;
            }

            // Delete the 5th image (XImageCollection is also 1‑based)
            page.Resources.Images.Delete(5);

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Image deleted and PDF saved to '{outputPath}'.");
    }
}