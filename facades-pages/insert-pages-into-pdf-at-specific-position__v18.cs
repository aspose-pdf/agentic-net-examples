// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to insert pages 2‑6 from a source PDF into a target PDF at page 114 using Aspose.Pdf's
// Document and PageCollection APIs.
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

        // Load the PDFs using the Document class (Facades PdfFileEditor does not expose InsertPage)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Ensure the source PDF actually contains pages 2‑6
        if (sourceDoc.Pages.Count < 6)
        {
            Console.Error.WriteLine("Source PDF does not contain pages 2‑6.");
            return;
        }

        // Insert pages 2‑6 from source into target at page 114 (1‑based index).
        // Insert inserts *before* the specified page number, so we keep inserting at the same index.
        const int insertPosition = 114;
        for (int pageNum = 2; pageNum <= 6; pageNum++)
        {
            // The page object can be inserted directly; Aspose.Pdf clones it internally.
            targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[pageNum]);
        }

        // Save the merged PDF
        targetDoc.Save(outputPath);
        Console.WriteLine($"Inserted pages 2‑6 from '{sourcePath}' into '{outputPath}' at position {insertPosition}.");
    }
}
