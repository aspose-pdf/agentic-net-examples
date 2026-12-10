// Insert Pages 5‑9 from Source PDF into Target PDF
//
// Demonstrates how to extract pages 5‑9 from a source PDF and insert them into a target PDF at a
// specific position using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";   // existing PDF to receive pages
        const string sourcePath = "source.pdf";   // PDF providing pages 5‑9
        const string outputPath = "merged.pdf";   // result file (will be created)

        // Verify that the input files exist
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

        // Load the target and source documents
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Create a temporary document that contains only the pages we want to insert (5‑9)
        Document pagesToInsert = new Document();
        // Aspose.Pdf pages collection is 1‑based
        for (int i = 5; i <= 9 && i <= sourceDoc.Pages.Count; i++)
        {
            // Add a copy of the source page to the temporary document
            pagesToInsert.Pages.Add(sourceDoc.Pages[i]);
        }

        // Insert the selected pages into the target document at page 59
        // Insert(pageNumber, PageCollection) inserts *before* the specified page number.
        // If the target has fewer than 59 pages, the pages are appended at the end.
        int insertAt = 59;
        if (insertAt > targetDoc.Pages.Count)
            insertAt = targetDoc.Pages.Count + 1; // append
        targetDoc.Pages.Insert(insertAt, pagesToInsert.Pages);

        // Save the merged document
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages 5‑9 from '{sourcePath}' into '{targetPath}' at page {insertAt}. Saved as '{outputPath}'.");
    }
}
