// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 4‑8 from a source PDF into a target PDF at page 7 using
// Aspose.Pdf's Document and Pages.Insert APIs.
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
        const string outputPath = "updated.pdf";

        // Verify input files exist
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

        // Pages 4‑8 from the source PDF (1‑based indexing)
        int firstPageToInsert = 4;
        int lastPageToInsert = 8;

        // Insert before page 7 of the target PDF (1‑based indexing)
        int insertAtPage = 7;

        // Load PDFs using the Document class (PdfFileEditor does not expose InsertPages)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert the selected pages one by one, adjusting the insertion index as we go
        for (int srcPageNum = firstPageToInsert; srcPageNum <= lastPageToInsert; srcPageNum++)
        {
            // Insert copies of the source pages into the target document
            targetDoc.Pages.Insert(insertAtPage, sourceDoc.Pages[srcPageNum]);
            // After each insertion the next page should be inserted after the one just added
            insertAtPage++;
        }

        // Save the updated PDF
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages {firstPageToInsert}-{lastPageToInsert} from '{sourcePath}' into '{targetPath}' at page {7}. Saved as '{outputPath}'.");
    }
}
