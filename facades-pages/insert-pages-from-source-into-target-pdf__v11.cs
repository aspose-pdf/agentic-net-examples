// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to insert specific pages (4‑6) from a source PDF into a target PDF at a given
// position using Aspose.Pdf's Document and Pages.Insert methods.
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

        // Load the PDFs using the Document class (the recommended way for page manipulation)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // The position where the first page will be inserted (1‑based index)
        int insertPosition = 26;

        // Insert pages 4, 5 and 6 from the source PDF into the target PDF
        for (int pageNumber = 4; pageNumber <= 6; pageNumber++)
        {
            // Pages.Insert inserts a copy of the specified page at the given position.
            // After each insertion the newly added page occupies the insert position,
            // so we increment the position for the next page.
            targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[pageNumber]);
            insertPosition++;
        }

        // Save the combined document
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 4‑6 from '{sourcePath}' have been inserted into '{targetPath}' at position 26.");
        Console.WriteLine($"Result saved as '{outputPath}'.");
    }
}
