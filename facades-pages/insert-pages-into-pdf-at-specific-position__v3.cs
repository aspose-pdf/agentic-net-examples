// Insert Pages from One PDF into Another at a Specific Position
//
// Demonstrates loading two PDFs, extracting pages 3‑6 from the source, and inserting them into the
// target document at page 37, then saving the result.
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
            // Load the documents
            Document targetDoc = new Document(targetPath);
            Document sourceDoc = new Document(sourcePath);

            // Create a temporary document that contains only pages 3‑6 from the source
            Document temp = new Document();
            for (int i = 3; i <= 6; i++)
            {
                // Pages collection is 1‑based
                temp.Pages.Add(sourceDoc.Pages[i]);
            }

            // Insert the temporary pages into the target document at position 37
            // Insert inserts *before* the specified page number, so using 37 places the
            // new pages after page 36 (i.e., at the desired location).
            targetDoc.Pages.Insert(37, temp.Pages);

            // Save the result
            targetDoc.Save(outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
