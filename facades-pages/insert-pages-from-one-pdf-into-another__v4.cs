// Insert Pages from One PDF into Another
//
// Demonstrates loading two PDFs with Aspose.Pdf, inserting pages 6‑9 from a source document into a
// target document at page 6, and saving the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "final.pdf";

        // Verify that the source and target PDFs exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        try
        {
            // Load the target PDF (the document we will modify)
            Document targetDoc = new Document(targetPath);
            // Load the source PDF (the document we will take pages from)
            Document sourceDoc = new Document(sourcePath);

            // Insert pages 6‑9 from source.pdf into target.pdf at page 6.
            // Aspose.Pdf uses 1‑based page indexing. Insert inserts *before* the specified page number.
            // By always inserting at position 6 we push previously inserted pages forward, preserving order.
            for (int pageNumber = 6; pageNumber <= 9; pageNumber++)
            {
                // Ensure the source page exists
                if (pageNumber > sourceDoc.Pages.Count)
                {
                    Console.Error.WriteLine($"Source PDF does not contain page {pageNumber}.");
                    break;
                }
                // Insert the page into the target document at position 6
                targetDoc.Pages.Insert(6, sourceDoc.Pages[pageNumber]);
            }

            // Save the modified document as the final output
            targetDoc.Save(outputPath);

            Console.WriteLine($"Pages 6‑9 from '{sourcePath}' inserted into '{targetPath}' at page 6. Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
