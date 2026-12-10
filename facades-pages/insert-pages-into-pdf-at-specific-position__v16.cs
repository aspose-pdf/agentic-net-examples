// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to insert the first three pages of a source PDF into a target PDF at page 107 using
// Aspose.Pdf's Document and PageCollection APIs.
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

        // Load the PDFs using the Document class (PdfFileEditor does not provide ExtractPages/InsertPage)
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Define the insertion position (1‑based). The pages will be inserted *before* the original page 107.
        int insertPosition = 107;

        // Ensure the source has at least 3 pages and the target has enough pages for the insertion point.
        int sourcePageCount = sourceDoc.Pages.Count;
        int targetPageCount = targetDoc.Pages.Count;
        if (sourcePageCount < 3)
        {
            Console.Error.WriteLine($"Source PDF must contain at least 3 pages (found {sourcePageCount}).");
            return;
        }
        if (insertPosition < 1 || insertPosition > targetPageCount + 1)
        {
            Console.Error.WriteLine($"Insert position {insertPosition} is out of range for target PDF with {targetPageCount} pages.");
            return;
        }

        // Insert pages 1‑3 from the source PDF into the target PDF.
        // After each insertion the subsequent pages shift, so we keep adding at (insertPosition + i - 1).
        for (int i = 1; i <= 3; i++)
        {
            // Insert a copy of the source page. The Insert method copies the page; the original remains unchanged.
            targetDoc.Pages.Insert(insertPosition + i - 1, sourceDoc.Pages[i]);
        }

        // Save the merged document.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages 1‑3 from '{sourcePath}' into '{targetPath}' at page {insertPosition}. Result saved as '{outputPath}'.");
    }
}
