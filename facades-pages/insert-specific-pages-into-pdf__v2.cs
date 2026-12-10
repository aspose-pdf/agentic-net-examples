// Insert Specific Pages from Source PDF into Target PDF
//
// Demonstrates how to extract pages 5‑8 from a source PDF and insert them at page 66 of a target
// PDF using Aspose.Pdf, then save the combined document.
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
        const string outputPath   = "combined.pdf";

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
            // Load the target document (the one into which pages will be inserted)
            using (Document targetDoc = new Document(targetPath))
            {
                // Load the source document (the one providing pages 5‑8)
                using (Document sourceDoc = new Document(sourcePath))
                {
                    // Create a temporary document that will hold only pages 5‑8
                    using (Document tempDoc = new Document())
                    {
                        // Pages are 1‑based; copy pages 5 through 8 inclusive
                        for (int i = 5; i <= 8 && i <= sourceDoc.Pages.Count; i++)
                        {
                            // Add the page from source to the temporary document
                            tempDoc.Pages.Add(sourceDoc.Pages[i]);
                        }

                        // Insert the temporary pages into the target document at page 66
                        // Pages.Insert inserts before the specified page number.
                        // To insert after page 66, use 67; here we follow the requirement literally.
                        targetDoc.Pages.Insert(66, tempDoc.Pages);
                    }
                }

                // Save the combined document
                targetDoc.Save(outputPath);
            }

            Console.WriteLine($"Pages 5‑8 from '{sourcePath}' inserted into '{targetPath}' at page 66.");
            Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}