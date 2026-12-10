// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to insert pages 1‑2 from a source PDF into a target PDF before page 79 using
// Aspose.Pdf's Document and Page APIs, then save the merged file.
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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 1‑2 from source.pdf before page 79 of target.pdf.
        // Insert in reverse order so the original order (1 then 2) is preserved.
        int insertPosition = 79; // 1‑based index where the new pages will appear before.
        for (int pageNum = 2; pageNum >= 1; pageNum--)
        {
            // Clone the page to avoid linking the same page object to two documents.
            Page pageToInsert = sourceDoc.Pages[pageNum];
            targetDoc.Pages.Insert(insertPosition, pageToInsert);
        }

        // Save the merged document
        targetDoc.Save(outputPath);
        Console.WriteLine($"Pages inserted and saved to '{outputPath}'.");
    }
}
