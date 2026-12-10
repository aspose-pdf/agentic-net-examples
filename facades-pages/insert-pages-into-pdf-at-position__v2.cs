// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to take pages 1‑3 from a source PDF and insert them into a target PDF starting at page
// 35, then save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input files
        const string sourcePath = "source.pdf";   // PDF from which pages will be taken
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string resultPath = "result.pdf";   // Final PDF after insertion

        // Verify that source and target files exist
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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage in recent versions)
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Pages to insert from the source PDF (1‑based indexing)
        int[] pagesToInsert = new int[] { 1, 2, 3 };

        // Insert the specified pages at position 35 in the target PDF.
        // The Pages.Insert method inserts a copy of the page at the given 1‑based index.
        // We insert sequentially so that the original order (1,2,3) is preserved.
        int insertPosition = 35; // 1‑based page number where insertion starts
        foreach (int pageNumber in pagesToInsert)
        {
            // Ensure the requested page exists in the source document
            if (pageNumber < 1 || pageNumber > sourceDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Source PDF does not contain page {pageNumber}.");
                continue;
            }
            // Insert a copy of the source page into the target document
            targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[pageNumber]);
            // Move the insertion point forward so the next page is placed after the previously inserted one
            insertPosition++;
        }

        // Save the result
        targetDoc.Save(resultPath);

        Console.WriteLine($"Pages 1‑3 from '{sourcePath}' inserted into '{targetPath}' at position 35.");
        Console.WriteLine($"Result saved as '{resultPath}'.");
    }
}
