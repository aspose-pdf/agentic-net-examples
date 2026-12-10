// Insert Pages from One PDF into Another
//
// Demonstrates how to copy pages 4‑8 from a source PDF and insert them at page 39 of a target PDF
// using Aspose.Pdf, then save the result as a new file.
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

        // Verify that the source and target files exist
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

        // Load the PDFs using the Document class (the recommended way for page manipulation)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Pages to copy from the source PDF (4‑through‑8, 1‑based indexing)
        int firstSourcePage = 4;
        int lastSourcePage = 8;

        // Position in the target PDF where the first page will be inserted (before page 39)
        // Insert method uses a 1‑based index, so we insert at 39 to place before the original page 39.
        int insertAtPage = 39;

        // Insert each page from the source PDF in order. After each insertion the target page count grows,
        // so we keep inserting at the same logical position (insertAtPage + offset).
        int offset = 0;
        for (int srcPageNum = firstSourcePage; srcPageNum <= lastSourcePage; srcPageNum++)
        {
            // Pages collection is 1‑based, so sourceDoc.Pages[srcPageNum] is valid.
            targetDoc.Pages.Insert(insertAtPage + offset, sourceDoc.Pages[srcPageNum]);
            offset++; // next page should be inserted after the one we just added
        }

        // Save the merged document to the desired output path
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages {firstSourcePage}-{lastSourcePage} from '{sourcePath}' into '{outputPath}' at position {insertAtPage}.");
    }
}
