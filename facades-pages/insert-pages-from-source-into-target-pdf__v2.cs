// Insert Pages from Source PDF into Target PDF
//
// Demonstrates loading two PDF documents with Aspose.Pdf, extracting pages 1‑2 from a source PDF,
// inserting them into a target PDF at page 3, and saving the merged result.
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
            // Load both PDFs using the Document class (the recommended way for page manipulation)
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Insert pages 1‑2 from sourceDoc into targetDoc at page 3.
            // Pages.Insert inserts *before* the specified index (1‑based).
            // After each insertion the target index must be incremented so the next page is placed after the previously inserted one.
            int insertAt = 3; // desired position in the final document (1‑based)
            for (int i = 1; i <= 2; i++)
            {
                // Insert the i‑th page from sourceDoc at the current position.
                targetDoc.Pages.Insert(insertAt + i - 1, sourceDoc.Pages[i]);
            }

            // Save the merged result.
            targetDoc.Save(outputPath);
            Console.WriteLine($"Inserted pages 1‑2 from '{sourcePath}' into '{targetPath}' at page 3. Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF manipulation: {ex.Message}");
        }
    }
}
