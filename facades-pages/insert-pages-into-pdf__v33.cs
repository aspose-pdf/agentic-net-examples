// Insert Pages from One PDF into Another
//
// Shows how to copy pages 3‑7 from a source PDF and insert them at page 113 of a target PDF using
// Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath = "updated.pdf";  // Resulting PDF after insertion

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

        // Load both PDFs using the Document class (the recommended way).
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Define the page range to copy (3‑7) and the insertion point (page 113).
        // Aspose.Pdf uses 1‑based page numbers.
        int firstPageToCopy = 3;
        int lastPageToCopy = 7;
        int insertAtPage = 113; // pages will be inserted *before* this page number

        // Insert each page from the source into the target.
        // After each insertion we increment the insertion index so that the next page
        // is placed after the previously inserted one.
        for (int srcPageNum = firstPageToCopy; srcPageNum <= lastPageToCopy; srcPageNum++)
        {
            // Clone the source page to avoid modifying the original document.
            Page pageToInsert = sourceDoc.Pages[srcPageNum];
            targetDoc.Pages.Insert(insertAtPage, pageToInsert);
            insertAtPage++; // move the insertion point forward for the next page
        }

        // Save the modified PDF.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages {firstPageToCopy}-{lastPageToCopy} from '{sourcePath}' inserted into '{outputPath}' at page {113}.");
    }
}
