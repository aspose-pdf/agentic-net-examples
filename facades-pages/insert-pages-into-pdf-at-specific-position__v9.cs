// Insert Pages from One PDF into Another at a Specific Position
//
// Demonstrates how to extract pages 5‑6 from a source PDF and insert them into a target PDF at page
// 82 using Aspose.Pdf, then save the result as a new file.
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

        // Verify that the source and target files exist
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

        // Pages to insert from the source PDF (pages 5 and 6 – 1‑based indexing)
        int[] pagesToInsert = new int[] { 5, 6 };

        // Page number in the target PDF where the pages will be inserted (1‑based)
        int insertAtPage = 82;

        // Load both PDFs using the Document class (the recommended way for page manipulation)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert each page from the source PDF into the target PDF at the desired position.
        // After each insertion we increment the insertion index so that the next page is placed
        // directly after the previously inserted one.
        int currentInsertPos = insertAtPage;
        foreach (int srcPageNum in pagesToInsert)
        {
            // Validate source page number
            if (srcPageNum < 1 || srcPageNum > sourceDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Source page {srcPageNum} is out of range. Skipping.");
                continue;
            }

            // Clone the source page and insert it into the target document.
            Page pageToInsert = sourceDoc.Pages[srcPageNum];
            targetDoc.Pages.Insert(currentInsertPos, pageToInsert);
            currentInsertPos++; // move insertion point forward for the next page
        }

        // Save the resulting PDF
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages {pagesToInsert[0]}-{pagesToInsert[pagesToInsert.Length - 1]} from '{sourcePath}' into '{targetPath}' at page {insertAtPage}. Output saved as '{outputPath}'.");
    }
}
