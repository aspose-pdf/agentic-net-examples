// Insert Pages from One PDF into Another
//
// Shows how to copy pages 5‑8 from a source PDF and insert them at page 78 of a target PDF using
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
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "updated.pdf";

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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPages)
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Pages to copy: 5‑8 (1‑based indexing). Insert them into target at page 78.
        // The Insert method inserts *before* the specified page number, so we keep a running index.
        int insertPosition = 78; // desired position in the target document (1‑based)
        for (int srcPage = 5; srcPage <= 8; srcPage++)
        {
            // Ensure the source page exists
            if (srcPage > sourceDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Source PDF does not contain page {srcPage}.");
                break;
            }
            // Insert the page. After each insertion the target page count grows, so we increment the position.
            targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[srcPage]);
            insertPosition++; // next page should be inserted after the one just added
        }

        // Save the updated PDF
        targetDoc.Save(outputPath);
        Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
    }
}
