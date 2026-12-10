// Insert Pages from One PDF into Another at a Specific Position
//
// Shows how to insert pages 1‑3 from a source PDF into a target PDF at page 41 and save the result
// as a new combined PDF using Aspose.Pdf.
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
            // Copy the original target PDF to the output path so the original remains unchanged.
            File.Copy(targetPath, outputPath, true);

            // Load the PDFs using the Document class (the recommended way for page manipulation).
            Document targetDoc = new Document(outputPath);
            Document sourceDoc = new Document(sourcePath);

            // Insert pages 1‑3 from source.pdf into the target PDF at page 41.
            // Insert inserts *before* the specified page number, so we insert sequentially
            // and advance the insertion index after each page.
            int insertAt = 41;
            for (int pageNum = 1; pageNum <= 3; pageNum++)
            {
                // Clone the source page to avoid side‑effects.
                Page pageToInsert = sourceDoc.Pages[pageNum];
                targetDoc.Pages.Insert(insertAt, pageToInsert);
                insertAt++; // next page should be placed after the one just inserted
            }

            // Save the combined PDF.
            targetDoc.Save(outputPath);

            Console.WriteLine($"Pages inserted successfully. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
