// Insert Specific Pages from One PDF into Another
//
// Shows how to insert pages 4‑6 from a source PDF into a target PDF at page 56 using Aspose.Pdf's
// Document and PageCollection APIs.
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
        const string outputPath = "combined.pdf";

        // Verify that the input files exist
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

        // Load the PDFs using the Document class (PdfFileEditor does not provide InsertPage)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Pages to insert from the source PDF (1‑based indexing)
        int[] pagesToInsert = new int[] { 4, 5, 6 };

        // Insert the selected pages into the target PDF at page 56.
        // After each insertion the insertion point moves forward, so we add the loop index.
        int insertAtPage = 56; // 1‑based page number where the first page will be inserted
        for (int i = 0; i < pagesToInsert.Length; i++)
        {
            int srcPageNumber = pagesToInsert[i];
            // Insert the source page before the page number (insertAtPage + i)
            targetDoc.Pages.Insert(insertAtPage + i, sourceDoc.Pages[srcPageNumber]);
        }

        // Save the combined PDF
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages 4‑6 from '{sourcePath}' into '{targetPath}' at page 56. Result saved as '{outputPath}'.");
    }
}
