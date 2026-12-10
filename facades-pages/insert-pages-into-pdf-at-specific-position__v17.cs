// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to load two PDFs, clone pages 1‑2 from the source document, and insert them into the
// target document at page 112, then save the result.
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

        // Verify input files exist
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

        // Load PDFs using Document (PdfFileEditor does not expose InsertPages in recent versions)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 1‑2 from source.pdf into target.pdf at page 112 (1‑based index)
        int insertPosition = 112; // position where the first page will be inserted
        for (int pageNumber = 1; pageNumber <= 2; pageNumber++)
        {
            // Clone the page from the source document
            Page pageToInsert = sourceDoc.Pages[pageNumber];
            // Insert the page into the target document
            targetDoc.Pages.Insert(insertPosition, pageToInsert);
            // After insertion the next page should be placed after the one we just added
            insertPosition++;
        }

        // Save the result as final.pdf
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 1‑2 from '{sourcePath}' inserted into '{outputPath}' at position 112.");
    }
}
