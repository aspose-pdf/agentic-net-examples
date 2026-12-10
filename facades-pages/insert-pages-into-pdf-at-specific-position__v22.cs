// Insert Pages from One PDF into Another at Specific Position
//
// Demonstrates extracting pages 1‑3 from a source PDF and inserting them into a target PDF at page
// 27 using Aspose.Pdf.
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

        // Load the documents
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Create a temporary document that contains only the pages we want to insert (1‑3)
        Document pagesToInsert = new Document();
        for (int i = 1; i <= 3 && i <= sourceDoc.Pages.Count; i++)
        {
            // Add a copy of each required page to the temporary document
            pagesToInsert.Pages.Add(sourceDoc.Pages[i]);
        }

        // Insert the selected pages at position 27 (Aspose uses 1‑based page numbers)
        // If the target has fewer than 27 pages, the pages will be appended at the end.
        int insertPosition = 27;
        if (insertPosition > targetDoc.Pages.Count + 1)
            insertPosition = targetDoc.Pages.Count + 1; // append if out of range

        targetDoc.Pages.Insert(insertPosition, pagesToInsert.Pages);

        // Save the result
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 1‑3 from '{sourcePath}' inserted into '{targetPath}' at page {insertPosition}. Result saved as '{outputPath}'.");
    }
}
