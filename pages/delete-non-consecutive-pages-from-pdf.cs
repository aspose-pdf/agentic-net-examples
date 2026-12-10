// Delete Non-Consecutive Pages from PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, removing pages 3, 6, and 9, and saving the result as
// a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "NonConsecutiveDeleted.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete pages in descending order to avoid index shifting (1‑based indexing)
            int[] pagesToDelete = { 9, 6, 3 };
            foreach (int pageNum in pagesToDelete)
            {
                if (pageNum >= 1 && pageNum <= doc.Pages.Count)
                {
                    doc.Pages.Delete(pageNum);
                }
            }

            // Save the resulting PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Saved PDF without pages 3, 6, and 9 to '{outputPath}'.");
    }
}