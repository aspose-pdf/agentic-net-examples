// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to extract pages 5‑8 from a source PDF and insert them into a target PDF at page
// 12 using Aspose.Pdf's Document and Pages.Insert methods.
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

        try
        {
            // Load the source and target PDFs using the Document class (PdfFileEditor no longer provides BindPdf)
            Document sourceDoc = new Document(sourcePath);
            Document targetDoc = new Document(targetPath);

            // Pages are 1‑based. Insert pages 5‑8 from source into target at page 12.
            int insertPosition = 12; // position in the target where the first page will be inserted
            for (int pageNumber = 5; pageNumber <= 8; pageNumber++)
            {
                // Clone the page from the source document
                Page pageToInsert = sourceDoc.Pages[pageNumber];
                // Insert the cloned page into the target document at the current insert position
                targetDoc.Pages.Insert(insertPosition, pageToInsert);
                // Advance the insert position so that subsequent pages are placed after the newly inserted one
                insertPosition++;
            }

            // Save the resulting PDF
            targetDoc.Save(outputPath);

            Console.WriteLine($"Inserted pages 5‑8 from '{sourcePath}' into '{targetPath}' at page 12. Saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
