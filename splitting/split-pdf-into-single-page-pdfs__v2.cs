// Split PDF into Single-Page PDFs
//
// Opens a PDF, iterates through each page, creates a new document containing only that page, and
// saves each as an individually named PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputDir = "Pages";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Open the source PDF inside a using block for deterministic disposal
        using (Document srcDoc = new Document(inputPdf))
        {
            // Aspose.Pdf uses 1‑based page indexing (see global rule)
            for (int i = 1; i <= srcDoc.Pages.Count; i++)
            {
                // Create a new empty PDF document for the current page
                using (Document pageDoc = new Document())
                {
                    // Add the i‑th page from the source document to the new document
                    pageDoc.Pages.Add(srcDoc.Pages[i]);

                    // Build a file name like "Page_1.pdf", "Page_2.pdf", etc.
                    string outPath = Path.Combine(outputDir, $"Page_{i}.pdf");

                    // Save the single‑page document as PDF
                    pageDoc.Save(outPath);
                    Console.WriteLine($"Saved page {i} to '{outPath}'");
                }
            }
        }

        Console.WriteLine("All pages have been extracted.");
    }
}