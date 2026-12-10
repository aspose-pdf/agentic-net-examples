// Insert Pages 7‑10 from Source PDF into Target PDF
//
// Demonstrates how to load two PDF documents with Aspose.Pdf, extract specific pages from the
// source file, and insert them at the beginning of the target file before saving the merged result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "merged.pdf";

        // Verify input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Pages to insert from source (1‑based indexing)
        int[] pagesToInsert = new int[] { 7, 8, 9, 10 };

        // Insert at page 1 of the target (before the original first page)
        int insertAtPage = 1;

        // Load PDFs using the Document class (the recommended way)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert each selected source page into the target document
        foreach (int srcPageNum in pagesToInsert)
        {
            // Ensure the source page number is valid
            if (srcPageNum < 1 || srcPageNum > sourceDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Source page {srcPageNum} is out of range. Skipping.");
                continue;
            }

            // Insert the page at the current position
            targetDoc.Pages.Insert(insertAtPage, sourceDoc.Pages[srcPageNum]);
            // Move the insertion point forward so the next page appears after the one just added
            insertAtPage++;
        }

        // Save the merged result
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages 7‑10 from '{sourcePath}' into '{targetPath}' at page 1. Output saved as '{outputPath}'.");
    }
}
