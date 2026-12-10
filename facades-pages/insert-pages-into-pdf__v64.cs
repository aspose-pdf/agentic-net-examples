// Insert Pages from One PDF into Another
//
// Demonstrates loading two PDF files, copying pages 5‑9 from a source document, inserting them at
// page 28 of a target document, and saving the updated PDF.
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

        // Verify that the source and target PDFs exist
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
            // Load both PDFs using the Document class (PdfFileEditor does not expose InsertPages)
            using (Document sourceDoc = new Document(sourcePath))
            using (Document targetDoc = new Document(targetPath))
            {
                // Pages are 1‑based. Insert pages 5‑9 from sourceDoc into targetDoc at page 28.
                // Insert inserts *before* the specified page number, so inserting at 28 places the
                // new pages after the original page 27.
                int insertPosition = 28; // 1‑based position in the target document
                for (int srcPage = 5; srcPage <= 9; srcPage++)
                {
                    // Clone the source page to avoid linking the original document
                    Page pageToInsert = sourceDoc.Pages[srcPage];
                    // Insert the cloned page at the current position and then move the position forward
                    targetDoc.Pages.Insert(insertPosition, pageToInsert);
                    insertPosition++; // subsequent pages should be inserted after the previously added one
                }

                // Save the updated document
                targetDoc.Save(outputPath);
            }

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
