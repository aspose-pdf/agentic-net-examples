// Extract First and Last Pages from PDF
//
// Shows how to load a PDF with Aspose.Pdf, extract the first and last pages into separate Document
// objects, and save each page as an individual PDF file.
//
// Aspose.PDF for .NET 26.11.0 example (Splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string inputPath      = "input.pdf";
        const string firstPagePath  = "first_page.pdf";
        const string lastPagePath   = "last_page.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // Load the source PDF once
            using (Document src = new Document(inputPath))
            {
                // ----- Extract first page -----
                using (Document firstDoc = new Document())
                {
                    // Aspose.Pdf uses 1‑based page indexing
                    firstDoc.Pages.Add(src.Pages[1]);
                    firstDoc.Save(firstPagePath); // saves as PDF
                }

                // ----- Extract last page -----
                using (Document lastDoc = new Document())
                {
                    int lastIndex = src.Pages.Count; // total pages, 1‑based
                    lastDoc.Pages.Add(src.Pages[lastIndex]);
                    lastDoc.Save(lastPagePath); // saves as PDF
                }
            }

            Console.WriteLine($"First page saved to '{firstPagePath}'.");
            Console.WriteLine($"Last page saved to '{lastPagePath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}