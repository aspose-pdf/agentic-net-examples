// Insert Pages from One PDF into Another
//
// Shows how to insert pages 3‑7 from a source PDF into a target PDF at page 64 and save the result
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
        const string outputPath = "merged.pdf";

        // Verify that the source and target files exist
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

        // Load the PDFs using the Document class (PdfFileEditor does not provide InsertPages)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 3‑7 from source.pdf into target.pdf at page 64 (1‑based indexing)
        int insertPosition = 64; // first page will be placed at this index
        for (int srcPage = 3; srcPage <= 7; srcPage++)
        {
            // Clone the page from the source document. The page object can be inserted directly.
            Page pageToInsert = sourceDoc.Pages[srcPage];
            targetDoc.Pages.Insert(insertPosition, pageToInsert);
            insertPosition++; // subsequent pages should follow the previously inserted one
        }

        // Save the merged PDF. The original target.pdf remains unchanged.
        targetDoc.Save(outputPath);
        Console.WriteLine($"Inserted pages 3‑7 from '{sourcePath}' into '{targetPath}' at page 64. Result saved as '{outputPath}'.");
    }
}
