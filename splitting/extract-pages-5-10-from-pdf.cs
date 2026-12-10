// Extract Pages 5‑10 from a PDF
//
// Demonstrates loading a PDF with Aspose.Pdf, copying a specific page range (pages 5 to 10) into a
// new document, and saving the result as a separate PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "extracted_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document sourceDoc = new Document(inputPath))
        {
            // Ensure the source has at least 10 pages
            if (sourceDoc.Pages.Count < 10)
            {
                Console.Error.WriteLine("Source PDF does not contain pages 5‑10.");
                return;
            }

            // Create a new empty PDF document
            using (Document newDoc = new Document())
            {
                // Pages are 1‑based; copy pages 5 through 10 inclusive
                for (int i = 5; i <= 10; i++)
                {
                    newDoc.Pages.Add(sourceDoc.Pages[i]);
                }

                // Save the new document as PDF
                newDoc.Save(outputPath);
                Console.WriteLine($"Pages 5‑10 saved to '{outputPath}'.");
            }
        }
    }
}