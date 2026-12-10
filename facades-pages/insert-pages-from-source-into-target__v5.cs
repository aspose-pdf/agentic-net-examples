// Insert Pages from Source PDF into Target PDF
//
// Demonstrates loading two PDFs, extracting pages 6‑9 from a source document, and inserting them at
// page 97 of a target document before saving the result.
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
            // Load both PDFs inside using blocks for deterministic disposal
            using (Document targetDoc = new Document(targetPath))
            using (Document sourceDoc = new Document(sourcePath))
            {
                // Create a temporary document that will hold pages 6‑9 from the source PDF
                using (Document tempDoc = new Document())
                {
                    // Ensure the source has enough pages before copying
                    for (int i = 6; i <= 9 && i <= sourceDoc.Pages.Count; i++)
                    {
                        // Add each required page to the temporary document
                        tempDoc.Pages.Add(sourceDoc.Pages[i]);
                    }

                    // Insert the temporary pages into the target document at page 97
                    // Pages.Insert(pageNumber, sourcePages) inserts before the specified page number (1‑based)
                    targetDoc.Pages.Insert(97, tempDoc.Pages);
                }

                // Save the modified target document as the final output
                targetDoc.Save(outputPath);
            }

            Console.WriteLine($"Inserted pages 6‑9 from '{sourcePath}' into '{targetPath}' at page 97. Saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}