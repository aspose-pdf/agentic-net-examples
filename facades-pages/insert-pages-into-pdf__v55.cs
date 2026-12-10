// Insert Pages from One PDF into Another
//
// Demonstrates how to extract pages 5‑7 from a source PDF and insert them at page 53 of a target
// PDF using Aspose.Pdf, then save the result.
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

        // Verify that the source and target files exist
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

        // Load the source and target PDFs
        Document sourceDoc = new Document(sourcePath);
        Document targetDoc = new Document(targetPath);

        // Create a temporary document that contains only pages 5‑7 from the source PDF
        Document tempDoc = new Document();
        for (int i = 5; i <= 7; i++)
        {
            // Pages collection is 1‑based; Add copies of the required pages
            tempDoc.Pages.Add(sourceDoc.Pages[i]);
        }

        // Insert the pages from the temporary document into the target document at page 53
        // The Insert method takes the page number (1‑based) where the new pages will be placed
        // and a PageCollection (tempDoc.Pages) to insert.
        targetDoc.Pages.Insert(53, tempDoc.Pages);

        // Save the modified document to the requested output file name
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages 5‑7 from '{sourcePath}' into '{targetPath}' at page 53. Saved as '{outputPath}'.");
    }
}
