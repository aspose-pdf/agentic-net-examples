// Export PDF Pages to Separate Files
//
// Shows how to split a PDF into individual page PDFs by iterating over each page with Aspose.Pdf
// and saving each page as its own document.
//
// Aspose.PDF for .NET 26.11.0 example (Basic operations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";          // source PDF
        const string outputDir = "SplitPages";         // folder for individual pages

        // Verify source file exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputDir);

        // Load the source PDF inside a using block for deterministic disposal
        using (Document srcDoc = new Document(inputPdf))
        {
            // Aspose.Pdf uses 1‑based page indexing
            for (int i = 1; i <= srcDoc.Pages.Count; i++)
            {
                // Create a new empty PDF for the current page
                using (Document singlePageDoc = new Document())
                {
                    // Add the i‑th page from the source document
                    singlePageDoc.Pages.Add(srcDoc.Pages[i]);

                    // Build output file name, e.g., Page_1.pdf
                    string outPath = Path.Combine(outputDir, $"Page_{i}.pdf");

                    // Save the single‑page PDF
                    singlePageDoc.Save(outPath);
                    Console.WriteLine($"Saved page {i} → {outPath}");
                }
            }
        }

        Console.WriteLine("All pages have been exported.");
    }
}