// Delete Pages 6‑8 from a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, removing pages 6 through 8 in descending order, and
// saving the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document with deterministic disposal
        using (Document doc = new Document(inputPath))
        {
            // Delete pages 8, 7, and 6 in descending order (1‑based indexing)
            for (int pageNumber = 8; pageNumber >= 6; pageNumber--)
            {
                // Guard against out‑of‑range deletions
                if (pageNumber <= doc.Pages.Count)
                {
                    doc.Pages.Delete(pageNumber);
                }
            }

            // Save the modified PDF
            doc.Save(outputPath);
        }

        Console.WriteLine($"Pages 6‑8 removed. Saved to '{outputPath}'.");
    }
}