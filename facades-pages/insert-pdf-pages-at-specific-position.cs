// Insert PDF Pages at Specific Position
//
// Demonstrates how to insert pages 1‑5 from a source PDF into a target PDF at page 8 using
// Aspose.Pdf's Document and Pages.Insert methods.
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
        const string mergedPath = "merged.pdf";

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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage in recent versions)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 1‑5 from source.pdf into target.pdf at position 8 (1‑based index)
        int insertPosition = 8; // position in the target where the first page will be inserted
        for (int pageNumber = 1; pageNumber <= 5; pageNumber++)
        {
            // Pages.Insert inserts a copy of the specified source page at the given index.
            // The index is 1‑based; after each insertion the subsequent pages shift, so we increment the position.
            targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[pageNumber]);
            insertPosition++; // next page should be inserted after the one just added
        }

        // Save the merged document
        targetDoc.Save(mergedPath);

        Console.WriteLine($"Pages 1‑5 from '{sourcePath}' inserted into '{targetPath}' at position 8.");
        Console.WriteLine($"Merged document saved as '{mergedPath}'.");
    }
}
