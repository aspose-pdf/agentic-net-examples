// Insert Pages from Source PDF into Target PDF
//
// Shows how to extract pages 2‑3 from a source PDF and insert them at page 77 of a target PDF using
// Aspose.Pdf, then save the combined document.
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
        const string outputPath = "final.pdf";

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

        // Load the target PDF
        using (Document targetDoc = new Document(targetPath))
        {
            // Load the source PDF
            using (Document sourceDoc = new Document(sourcePath))
            {
                // Create a temporary document that will hold pages 2‑3 from the source
                using (Document temp = new Document())
                {
                    // Aspose.Pdf uses 1‑based page indexing
                    // Add page 2
                    temp.Pages.Add(sourceDoc.Pages[2]);
                    // Add page 3
                    temp.Pages.Add(sourceDoc.Pages[3]);

                    // Insert the temporary pages into the target at page 77
                    // The Insert method takes the position (1‑based) and a PageCollection
                    targetDoc.Pages.Insert(77, temp.Pages);
                }
            }

            // Save the modified target as the final PDF
            targetDoc.Save(outputPath);
        }

        Console.WriteLine($"Pages 2‑3 from '{sourcePath}' inserted into '{targetPath}' at page 77.");
        Console.WriteLine($"Result saved as '{outputPath}'.");
    }
}