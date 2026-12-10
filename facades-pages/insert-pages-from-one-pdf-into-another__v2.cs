// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 5‑8 from a source PDF into a target PDF after page 3 using
// Aspose.Pdf's Document and PageCollection APIs.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages 5‑8 to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath = "final.pdf";    // Resulting PDF

        // Verify that input files exist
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
            // Load both PDFs using the Document class (PdfFileEditor does not provide InsertPage)
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Pages to copy from source (5‑8) – 1‑based indexing
            int startPage = 5;
            int endPage   = 8;

            // Insert after page 3 => insertion index is 4 (Pages.Insert uses 1‑based index)
            int insertAfter = 3;
            int insertIndex = insertAfter + 1; // first insertion position

            // Insert each page in order preserving the original sequence
            for (int srcPageNum = startPage; srcPageNum <= endPage; srcPageNum++)
            {
                // Get the page from the source document
                Page srcPage = sourceDoc.Pages[srcPageNum];
                // Insert a copy into the target document at the current index
                targetDoc.Pages.Insert(insertIndex, srcPage);
                // Advance the insertion point for the next page
                insertIndex++;
            }

            // Save the merged PDF
            targetDoc.Save(outputPath);

            Console.WriteLine($"Pages {startPage}‑{endPage} from '{sourcePath}' inserted into '{targetPath}' after page {insertAfter}.");
            Console.WriteLine($"Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
