// Insert Specific Pages from One PDF into Another
//
// Demonstrates how to extract pages 5‑8 from a source PDF and insert them at page 20 of a target
// PDF using Aspose.Pdf, then save the resulting document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string targetPath   = "target.pdf";
        const string sourcePath   = "source.pdf";
        const string resultPath   = "result.pdf";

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
            // Load the target and source documents
            using (Document targetDoc = new Document(targetPath))
            using (Document sourceDoc = new Document(sourcePath))
            {
                // Create a temporary document that will hold pages 5‑8 from the source
                using (Document tempDoc = new Document())
                {
                    // Pages are 1‑based; copy pages 5 through 8
                    for (int i = 5; i <= 8 && i <= sourceDoc.Pages.Count; i++)
                    {
                        // Add the page to the temporary document
                        tempDoc.Pages.Add(sourceDoc.Pages[i]);
                    }

                    // Insert the extracted pages into the target document at page 20
                    // Insert(pageNumber, PageCollection) inserts before the specified page number
                    // If the target has fewer than 20 pages, Insert will append at the end
                    int insertAt = Math.Min(20, targetDoc.Pages.Count + 1);
                    targetDoc.Pages.Insert(insertAt, tempDoc.Pages);
                }

                // Save the modified document
                targetDoc.Save(resultPath);
            }

            Console.WriteLine($"Pages 5‑8 from '{sourcePath}' inserted into '{targetPath}' at page 20. Result saved as '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}