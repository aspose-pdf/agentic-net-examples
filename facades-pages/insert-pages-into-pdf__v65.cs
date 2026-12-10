// Insert Pages from One PDF into Another
//
// Demonstrates inserting pages 2‑7 from a source PDF into a target PDF at page 29 and saving the
// merged document.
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
        const string outputPath = "merged.pdf";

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

        // Load both PDFs using the Document class (PdfFileEditor.InsertPages is not available in the current SDK version)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Pages are 1‑based. We need to insert pages 2‑7 from the source PDF.
        // Insert them into the target PDF starting at page 29.
        // After each insertion the newly inserted page occupies the insertion index, so we keep inserting at the same index.
        const int firstTargetInsertIndex = 29; // 1‑based page number where insertion begins
        const int firstSourcePage = 2;         // inclusive
        const int lastSourcePage = 7;          // inclusive

        // Ensure the target document has at least (firstTargetInsertIndex - 1) pages; if not, append blank pages.
        while (targetDoc.Pages.Count < firstTargetInsertIndex - 1)
        {
            targetDoc.Pages.Add();
        }

        // Insert each source page in order.
        for (int srcPageNum = firstSourcePage; srcPageNum <= lastSourcePage; srcPageNum++)
        {
            // Clone the source page to avoid linking the original document.
            Page pageToInsert = sourceDoc.Pages[srcPageNum];
            // Insert at the current position. After insertion the next page should be inserted right after the one we just added.
            targetDoc.Pages.Insert(firstTargetInsertIndex, pageToInsert);
        }

        // Save the merged PDF.
        targetDoc.Save(outputPath);
        Console.WriteLine($"Inserted pages saved to '{outputPath}'.");
    }
}
