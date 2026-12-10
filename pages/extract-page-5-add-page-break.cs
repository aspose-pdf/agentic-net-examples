// Extract Page 5 and Insert Page Break in PDF
//
// Demonstrates how to extract a specific page from a PDF, insert a blank page as a page break, and
// save the resulting document using Aspose.Pdf.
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
        const string outputPath = "extracted_with_break.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the source PDF
        using (Document src = new Document(inputPath))
        {
            // Verify that the source has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (src.Pages.Count < 5)
            {
                Console.Error.WriteLine("Source PDF contains fewer than 5 pages.");
                return;
            }

            // Create a new document to hold the extracted page
            using (Document newDoc = new Document())
            {
                // Add page 5 from the source document (pages are 1‑based)
                newDoc.Pages.Add(src.Pages[5]);

                // Insert a blank page at index 2 (i.e., after the first page)
                // Pages.Insert creates a new empty page when called with only the index.
                newDoc.Pages.Insert(2);

                // Save the resulting PDF
                newDoc.Save(outputPath);
            }
        }

        Console.WriteLine($"Extracted page with page break saved to '{outputPath}'.");
    }
}
