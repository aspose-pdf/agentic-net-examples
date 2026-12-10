// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to extract pages 2‑6 from a source PDF and insert them at a specific position in
// another PDF using Aspose.Pdf.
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

        // Work on a copy so the original target stays unchanged
        File.Copy(targetPath, outputPath, true);

        // Load the target (the copy) and the source documents
        Document targetDoc = new Document(outputPath);
        Document sourceDoc = new Document(sourcePath);

        // Pages 2‑6 (inclusive) from the source PDF.
        int[] pagesToInsert = new int[] { 2, 3, 4, 5, 6 };

        // Build a temporary document that contains only the pages we want to insert.
        Document tempDoc = new Document();
        foreach (int pageNum in pagesToInsert)
        {
            // Aspose.Pdf uses 1‑based indexing for pages.
            if (pageNum >= 1 && pageNum <= sourceDoc.Pages.Count)
            {
                // Add a copy of the source page to the temporary document.
                tempDoc.Pages.Add(sourceDoc.Pages[pageNum]);
            }
        }

        // Insert the selected pages into the target document at page 42.
        // The Insert method expects a 1‑based page number where the insertion will start.
        // If the target has fewer than 42 pages, the pages are appended at the end.
        int insertAt = 42;
        if (insertAt > targetDoc.Pages.Count)
            insertAt = targetDoc.Pages.Count + 1; // append

        targetDoc.Pages.Insert(insertAt, tempDoc.Pages);

        // Save the result.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 2‑6 from '{sourcePath}' inserted into '{targetPath}' at position 42.");
        Console.WriteLine($"Result saved as '{outputPath}'.");
    }
}
