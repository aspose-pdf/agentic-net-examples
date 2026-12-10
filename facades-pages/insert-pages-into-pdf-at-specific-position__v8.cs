// Insert Pages from One PDF into Another at Specific Position
//
// Shows how to extract pages 2‑5 from a source PDF and insert them into a target PDF at page 67,
// then save the result.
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

        // Ensure the source and target PDFs exist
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
            // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPages in recent versions)
            Document sourceDoc = new Document(sourcePath);
            Document targetDoc = new Document(targetPath);

            // Create a temporary document that contains only the pages we want to insert (pages 2‑5 from source)
            Document pagesToInsert = new Document();
            for (int i = 2; i <= 5; i++)
            {
                // Pages collection is 1‑based; Add clones of the source pages to the temporary document
                pagesToInsert.Pages.Add(sourceDoc.Pages[i]);
            }

            // Insert the selected pages into the target document at page 67.
            // The Insert method places the new pages *before* the page number supplied.
            // If the target has fewer than 66 pages, the pages are appended at the end.
            targetDoc.Pages.Insert(67, pagesToInsert.Pages);

            // Save the resulting PDF
            targetDoc.Save(outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
