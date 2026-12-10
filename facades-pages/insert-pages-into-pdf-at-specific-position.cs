// Insert Pages from One PDF into Another at Specific Position
//
// Demonstrates how to load two PDF documents with Aspose.Pdf, insert pages 6‑9 from a source PDF
// into a target PDF at page 2, and save the result as a new file.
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
        const string revisedPath = "revised.pdf";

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

        try
        {
            // Load both PDFs using the Document class (PdfFileEditor does not provide the needed InsertPage overload)
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Insert pages 6‑9 from source.pdf into target.pdf at position 2.
            // After each insertion the target page index shifts, so we calculate the correct insert position.
            int insertPosition = 2; // 1‑based index where the first page will be inserted
            for (int srcPage = 6; srcPage <= 9; srcPage++)
            {
                // Ensure the source page exists
                if (srcPage > sourceDoc.Pages.Count)
                {
                    Console.Error.WriteLine($"Source PDF does not contain page {srcPage}.");
                    break;
                }

                // Insert the page. The Pages.Insert method inserts *before* the specified index.
                targetDoc.Pages.Insert(insertPosition, sourceDoc.Pages[srcPage]);
                // Move the insert position forward for the next page so they appear in the original order.
                insertPosition++;
            }

            // Save the revised document
            targetDoc.Save(revisedPath);
            Console.WriteLine($"Inserted pages 6‑9 from '{sourcePath}' into '{revisedPath}' at page 2.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
