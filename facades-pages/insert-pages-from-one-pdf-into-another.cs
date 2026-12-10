// Insert Pages from One PDF into Another
//
// Shows how to insert pages 2‑5 from a source PDF into a target PDF at page 1 and save the result
// using Aspose.Pdf's Document and PageCollection APIs.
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
            // Load the PDFs using the Document class (PdfFileEditor does not provide Insert/InsertPage).
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Insert pages 2‑5 from source.pdf into target.pdf at page 1.
            // Pages collection is 1‑based. After each insertion we increment the insert position
            // so the pages appear in the original order.
            int insertPos = 1; // position in target where the next page will be inserted
            for (int srcPage = 2; srcPage <= 5; srcPage++)
            {
                // Ensure the source page exists.
                if (srcPage > sourceDoc.Pages.Count)
                {
                    Console.Error.WriteLine($"Source PDF does not contain page {srcPage}. Stopping insertion.");
                    break;
                }
                // Insert the page from source into target.
                targetDoc.Pages.Insert(insertPos, sourceDoc.Pages[srcPage]);
                insertPos++; // next page should be placed after the one just inserted
            }

            // Save the merged document.
            targetDoc.Save(resultPath);
            Console.WriteLine($"Insertion completed. Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
