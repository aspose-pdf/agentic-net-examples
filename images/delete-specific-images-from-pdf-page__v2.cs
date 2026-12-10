// Delete Specific Images from a PDF Page
//
// Demonstrates loading a PDF with Aspose.Pdf, selecting page 10, removing images at given indices,
// and saving the modified document.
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

        // Indices of images to delete (1‑based as used by Aspose.Pdf)
        int[] imageIndices = new int[] { 3, 7 };
        // Sort descending to avoid index shift when removing
        Array.Sort(imageIndices);
        Array.Reverse(imageIndices);

        using (Document doc = new Document(inputPath))
        {
            // Ensure the document has at least 10 pages
            if (doc.Pages.Count < 10)
            {
                Console.Error.WriteLine("Document has fewer than 10 pages.");
                return;
            }

            // Page indexing is 1‑based
            Page page = doc.Pages[10];

            // Verify the page contains enough images before attempting deletion
            int imageCount = page.Resources.Images.Count;
            foreach (int idx in imageIndices)
            {
                if (idx < 1 || idx > imageCount)
                {
                    Console.Error.WriteLine($"Image index {idx} is out of range (1‑{imageCount}). Skipping.");
                    continue;
                }

                // Delete the image at the specified 1‑based index
                page.Resources.Images.Delete(idx);
                // Adjust the count for subsequent checks
                imageCount--;
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Modified PDF saved to '{outputPath}'.");
    }
}
