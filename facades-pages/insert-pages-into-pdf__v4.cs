// Insert Pages from One PDF into Another
//
// Shows how to insert pages 5‑7 from a source PDF into a target PDF at page 4 and save the result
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
        const string outputPath = "combined.pdf";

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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Insert pages 5‑7 from source.pdf into target.pdf at page 4 (1‑based index)
        int insertPosition = 4; // position where the first page will be inserted
        for (int srcPage = 5; srcPage <= 7; srcPage++)
        {
            // Get the page from the source document
            Page pageToInsert = sourceDoc.Pages[srcPage];
            // Insert the page into the target document at the current position
            targetDoc.Pages.Insert(insertPosition, pageToInsert);
            // Move the insertion point forward for the next page
            insertPosition++;
        }

        // Save the combined PDF
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 5‑7 from '{sourcePath}' have been inserted into '{targetPath}' at page 4.");
        Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
    }
}