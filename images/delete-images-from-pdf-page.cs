// Delete Images from a PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, accessing page 9, removing the first four images from
// that page, and saving the updated document.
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

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF inside a using block for deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Aspose.Pdf uses 1‑based page indexing; page 9 is accessed with index 9
            if (doc.Pages.Count < 9)
            {
                Console.Error.WriteLine("The document has fewer than 9 pages.");
                return;
            }

            Page page = doc.Pages[9];

            // Access the image collection on the page
            var images = page.Resources.Images;

            // Delete images with indexes 0 through 3 (if they exist).
            // XImageCollection is 1‑based and provides Delete(index).
            // Remove from highest to lowest index to avoid shifting.
            int maxToDelete = Math.Min(4, images.Count); // we want to delete up to 4 images (indexes 1‑4)
            for (int i = maxToDelete; i >= 1; i--)
            {
                images.Delete(i);
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
