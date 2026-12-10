// Insert PDF Pages at a Specific Position
//
// Demonstrates how to insert pages 2‑4 from one PDF into another PDF at page 34 using Aspose.Pdf's
// Document and Pages.Insert APIs.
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

        // Verify files exist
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

        // Load the PDFs using the Document class (the recommended way).
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 2‑4 from sourceDoc into targetDoc at position 34.
        // The Insert method expects a 1‑based page index for the insertion point.
        // After each insertion the target page numbers shift, so we adjust the index.
        for (int srcPage = 2; srcPage <= 4; srcPage++)
        {
            int insertPosition = 34 + (srcPage - 2); // first insertion at 34, then 35, 36
            // Insert creates a copy of the source page inside the target document.
            targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[srcPage]);
        }

        // Save the merged document.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 2‑4 from '{sourcePath}' inserted into '{targetPath}' at position 34.");
        Console.WriteLine($"Merged document saved as '{outputPath}'.");
    }
}
