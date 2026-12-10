// Insert Pages from One PDF into Another at Specific Position
//
// Demonstrates copying pages 2‑6 from a source PDF and inserting them into a target PDF at page 103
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
            // Load the target PDF (the file we will modify) and the source PDF (the pages we will copy)
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Define the range of pages to copy from the source (2‑6 inclusive)
            int startPage = 2;
            int endPage   = 6;

            // Define the position in the target where the pages will be inserted.
            // Aspose.Pdf uses 1‑based indexing. Inserting at page 103 means the new pages will appear
            // before the original page 103. After each insertion we increment the insert index so the
            // next page is placed after the previously inserted one.
            int insertAt = 103;

            for (int i = startPage; i <= endPage; i++)
            {
                // Clone the page from the source document
                Page pageToInsert = sourceDoc.Pages[i];
                // Insert the cloned page into the target document at the desired position
                targetDoc.Pages.Insert(insertAt, pageToInsert);
                // Move the insertion point forward for the next page
                insertAt++;
            }

            // Save the modified document to the output path
            targetDoc.Save(outputPath);
            Console.WriteLine($"Pages inserted successfully. Updated file saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
