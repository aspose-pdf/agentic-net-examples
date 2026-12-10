// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf to insert specific pages (4‑6) from a source PDF into a target
// PDF at page 2 and save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "combined.pdf";

        // Verify input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // Load PDFs using Document (the core API)
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Pages to insert from source (1‑based indexing). Insert in reverse order
            // so that the final order is 4,5,6.
            for (int pageNumber = 6; pageNumber >= 4; pageNumber--)
            {
                // Insert before page 2 of the target document
                targetDoc.Pages.Insert(2, sourceDoc.Pages[pageNumber]);
            }

            // Save the combined PDF
            targetDoc.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
