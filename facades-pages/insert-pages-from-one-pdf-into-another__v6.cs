// Insert Pages from One PDF into Another
//
// Demonstrates extracting pages 2‑5 from a source PDF and inserting them at page 25 of a target PDF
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

        // Load both PDFs using the Document class (the recommended way for page manipulation)
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Insert pages 2‑5 from sourceDoc into targetDoc at page 25.
        // The Insert method inserts a page *before* the specified index, so we keep track of the shifting position.
        int insertPosition = 25; // 1‑based page number where the first page will be inserted
        for (int srcPage = 2; srcPage <= 5; srcPage++)
        {
            // Clone the source page to avoid side‑effects on the original document
            Page pageToInsert = sourceDoc.Pages[srcPage];
            // Insert the cloned page into the target document
            targetDoc.Pages.Insert(insertPosition, pageToInsert);
            // After each insertion the next page should be placed after the one we just added
            insertPosition++;
        }

        // Save the modified document as the result file
        targetDoc.Save(resultPath);

        Console.WriteLine($"Pages 2‑5 from '{sourcePath}' inserted into '{targetPath}' at page 25. Result saved to '{resultPath}'.");
    }
}
