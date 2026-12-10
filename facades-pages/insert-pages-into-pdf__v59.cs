// Insert Pages from One PDF into Another
//
// Demonstrates how to load two PDFs with Aspose.Pdf, insert pages 1‑4 from a source document into a
// target document at a specific position, and save the result.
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
            // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage in recent versions).
            Document sourceDoc = new Document(sourcePath);
            Document targetDoc = new Document(targetPath);

            // Insert pages 1‑4 from sourceDoc before page 58 of targetDoc.
            // Aspose.Pdf uses 1‑based page indexes.
            int insertAt = 58; // position where the first page will be inserted (before this page)
            for (int i = 1; i <= 4; i++)
            {
                // Insert each page sequentially. After each insertion the target page count grows,
                // so we offset by (i‑1) to keep inserting after the previously inserted page.
                targetDoc.Pages.Insert(insertAt + i - 1, sourceDoc.Pages[i]);
            }

            // Save the modified PDF.
            targetDoc.Save(outputPath);
            Console.WriteLine($"Pages 1‑4 from '{sourcePath}' inserted into '{targetPath}' at page {insertAt}.");
            Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
