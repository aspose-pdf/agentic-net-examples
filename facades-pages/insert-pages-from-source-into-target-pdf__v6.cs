// Insert Pages from Source PDF into Target PDF
//
// Demonstrates extracting pages 1‑3 from a source PDF and inserting them into a target PDF at page
// 2 using Aspose.Pdf, then saving the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;               // Core PDF API

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "final.pdf";

        // Verify input files exist
        if (!File.Exists(sourcePath) || !File.Exists(targetPath))
        {
            Console.Error.WriteLine("Source or target PDF not found.");
            return;
        }

        // Open both PDFs inside using blocks for deterministic disposal
        using (Document targetDoc = new Document(targetPath))
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Build a temporary document that holds only pages 1‑3 from the source PDF
            using (Document tempDoc = new Document())
            {
                // Aspose.Pdf uses 1‑based page indexing
                for (int i = 1; i <= 3 && i <= sourceDoc.Pages.Count; i++)
                {
                    // Add the page from source to the temporary document
                    tempDoc.Pages.Add(sourceDoc.Pages[i]);
                }

                // Insert the temporary pages into the target document at page number 2
                // Pages.Insert(pageNumber, sourcePageCollection) inserts before the specified page
                targetDoc.Pages.Insert(2, tempDoc.Pages);
            }

            // Save the modified target document as the final output
            targetDoc.Save(outputPath);
        }

        Console.WriteLine($"Inserted pages 1‑3 from '{sourcePath}' into '{targetPath}' at page 2.");
        Console.WriteLine($"Result saved as '{outputPath}'.");
    }
}