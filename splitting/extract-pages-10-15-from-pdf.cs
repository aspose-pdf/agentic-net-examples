// Extract Specific Pages from PDF
//
// Demonstrates how to load a PDF, extract pages 10 through 15, and save them as a new PDF using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "extracted.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF
        using (Document source = new Document(sourcePath))
        {
            // Create an empty target PDF
            using (Document target = new Document())
            {
                int startPage = 10; // inclusive, 1‑based indexing
                int endPage   = 15; // inclusive

                // Verify the source has enough pages
                if (source.Pages.Count < endPage)
                {
                    Console.Error.WriteLine($"Source PDF contains only {source.Pages.Count} pages. Cannot extract pages {startPage}-{endPage}.");
                    return;
                }

                // Add pages 10 through 15 to the target document
                for (int i = startPage; i <= endPage; i++)
                {
                    target.Pages.Add(source.Pages[i]);
                }

                // Save the resulting PDF
                target.Save(outputPath);
                Console.WriteLine($"Pages {startPage}-{endPage} saved to '{outputPath}'.");
            }
        }
    }
}