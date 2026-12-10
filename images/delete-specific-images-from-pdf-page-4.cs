// Delete Specific Images from PDF Page 4
//
// Loads a PDF, removes images at the given indices (1 and 3) from page 4, and saves the cleaned
// document.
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
        const string outputPath = "cleaned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Image indices to delete (1‑based as Aspose.Pdf collections are 1‑based)
        int[] indicesToDelete = new int[] { 1, 3 };
        // Delete in descending order to keep remaining indices valid
        Array.Sort(indicesToDelete);
        Array.Reverse(indicesToDelete);

        using (Document doc = new Document(inputPath))
        {
            // Verify that page 4 exists
            if (doc.Pages.Count < 4)
            {
                Console.Error.WriteLine("The document has fewer than 4 pages.");
                return;
            }

            Page page = doc.Pages[4];
            var images = page.Resources.Images; // XImageCollection

            foreach (int idx in indicesToDelete)
            {
                // Ensure the index is within the collection bounds
                if (idx >= 1 && idx <= images.Count)
                {
                    // XImageCollection uses 1‑based indexing; Delete removes the image at that position
                    images.Delete(idx);
                }
                else
                {
                    Console.Error.WriteLine($"Image index {idx} is out of range (1‑{images.Count}).");
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}