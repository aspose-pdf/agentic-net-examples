// Extract Pages 2‑4 from PDF and Save as New Document
//
// Demonstrates how to load a PDF with Aspose.Pdf, copy a range of pages (2‑4) into a new document,
// and save the result as a separate PDF file.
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
        const string outputPath = "extracted_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF and create an empty target PDF.
        using (Document source = new Document(inputPath))
        using (Document target = new Document())
        {
            // Aspose.Pdf uses 1‑based page indexing.
            // Copy pages 2 through 4 (if they exist) from the source to the target.
            for (int i = 2; i <= 4 && i <= source.Pages.Count; i++)
            {
                // Adding a page from another document creates a copy in the target document.
                target.Pages.Add(source.Pages[i]);
            }

            // Save the new document containing only the selected pages.
            target.Save(outputPath);
        }

        Console.WriteLine($"Pages 2‑4 have been saved to '{outputPath}'.");
    }
}
