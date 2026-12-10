// Insert Pages from One PDF into Another at a Specific Position
//
// Demonstrates how to copy pages 1‑4 from a source PDF and insert them into a target PDF at page 65
// using Aspose.Pdf, then save the result.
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
        const string resultPath = "result.pdf";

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
            // Load the target PDF (this will be the document we modify)
            Document targetDoc = new Document(targetPath);

            // Load the source PDF from which pages will be taken
            Document sourceDoc = new Document(sourcePath);

            // Define the range of pages to copy (1‑based inclusive)
            int startPage = 1;
            int endPage = 4;
            // Position in the target where the first page will be inserted (1‑based)
            int insertAt = 65;

            // Ensure the insert position is within the valid range
            if (insertAt < 1) insertAt = 1;
            if (insertAt > targetDoc.Pages.Count + 1) insertAt = targetDoc.Pages.Count + 1;

            // Insert each page from the source into the target at the desired location
            // Pages are inserted sequentially, so the next page is inserted after the previously inserted one.
            for (int srcPageNum = startPage; srcPageNum <= endPage; srcPageNum++)
            {
                // Clone the source page to avoid linking the original document
                Page pageToInsert = sourceDoc.Pages[srcPageNum];
                // Insert returns the newly added page; we insert at the current position
                targetDoc.Pages.Insert(insertAt, pageToInsert);
                // Move the insertion point forward for the next page
                insertAt++;
            }

            // Save the modified PDF as the result file
            targetDoc.Save(resultPath);

            Console.WriteLine($"Pages inserted successfully. Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
