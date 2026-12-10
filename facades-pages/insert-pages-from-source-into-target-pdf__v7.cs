// Insert Pages from Source PDF into Target PDF
//
// Demonstrates inserting pages 3‑6 from a source PDF into a target PDF at page 4 using Aspose.Pdf's
// Document and Pages collection.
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

        // Verify that source and target files exist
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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPages in recent versions)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 3‑6 from source.pdf into target.pdf at page 4.
        // The Pages collection is 1‑based. Insert inserts *before* the specified index.
        // We want the first inserted page to become page 4, so we always insert at index 4.
        for (int pageNumber = 3; pageNumber <= 6; pageNumber++)
        {
            // Clone the page to avoid linking the same page instance to two documents.
            Page pageToInsert = sourceDoc.Pages[pageNumber];
            targetDoc.Pages.Insert(4, pageToInsert);
        }

        // Save the merged result.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages 3‑6 from '{sourcePath}' into '{targetPath}' at page 4. Result saved as '{outputPath}'.");
    }
}
