// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to load two PDFs with Aspose.Pdf, extract pages 2‑3 from a source document, and
// insert them after page 38 of a target document, then save the result.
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

        // Load the source and target PDFs using the Document class (the recommended way)
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Validate that the source has at least pages 2‑3 and the target has at least 38 pages
        if (sourceDoc.Pages.Count < 3)
        {
            Console.Error.WriteLine("Source PDF does not contain pages 2‑3.");
            return;
        }
        if (targetDoc.Pages.Count < 38)
        {
            Console.Error.WriteLine("Target PDF does not contain 38 pages.");
            return;
        }

        // Insert pages 2‑3 from source after page 38 of the target.
        // In Aspose.Pdf the Insert method expects a 1‑based index where the new page will be placed.
        // To insert *after* page 38 we insert at position 39.
        // After inserting the first page the collection grows, so the second page is inserted at 40.
        targetDoc.Pages.Insert(39, sourceDoc.Pages[2]); // insert source page 2
        targetDoc.Pages.Insert(40, sourceDoc.Pages[3]); // insert source page 3

        // Save the updated PDF
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 2‑3 from '{sourcePath}' inserted into '{targetPath}' after page 38.");
        Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
    }
}
