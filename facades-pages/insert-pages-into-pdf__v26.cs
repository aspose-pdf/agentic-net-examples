// Insert Pages from One PDF into Another
//
// Shows how to insert pages 5‑8 from a source PDF into a target PDF at page 95 and save the result
// using Aspose.Pdf.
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
        const string resultPath = "result.pdf";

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

        // Load PDFs using Document (PdfFileEditor does not expose InsertPage in recent versions)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 5‑8 from source.pdf into target.pdf at page 95
        // Insert inserts *before* the specified index, so we insert sequentially
        // adjusting the index as we add pages.
        int insertPosition = 95; // 1‑based page number where insertion should start
        for (int srcPage = 5; srcPage <= 8; srcPage++)
        {
            // Pages collection is 1‑based. Insert the page from sourceDoc into targetDoc.
            targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[srcPage]);
            // After insertion, the next page should be placed after the one we just added.
            insertPosition++;
        }

        // Save the result
        targetDoc.Save(resultPath);
        Console.WriteLine($"Inserted pages 5‑8 from '{sourcePath}' into '{resultPath}' at page 95.");
    }
}
