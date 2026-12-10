// Insert Pages 2‑5 from Source PDF into Target PDF
//
// Shows how to extract pages 2‑5 from a source PDF and insert them at page 13 of a target PDF, then
// save the result as a new file using Aspose.Pdf.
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
        const string outputPath = "updated.pdf";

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
            // Load the target and source PDFs
            using (Document targetDoc = new Document(targetPath))
            using (Document sourceDoc = new Document(sourcePath))
            {
                // Create a temporary document that will hold pages 2‑5 from the source PDF
                using (Document tempDoc = new Document())
                {
                    // Pages are 1‑based; copy pages 2 through 5
                    for (int pageNum = 2; pageNum <= 5; pageNum++)
                    {
                        // Ensure the source has the requested page
                        if (pageNum <= sourceDoc.Pages.Count)
                        {
                            tempDoc.Pages.Add(sourceDoc.Pages[pageNum]);
                        }
                        else
                        {
                            Console.Error.WriteLine($"Source PDF does not contain page {pageNum}.");
                            return;
                        }
                    }

                    // Insert the temporary pages into the target document at page 13
                    // Insert inserts before the specified page number (1‑based)
                    // If target has fewer than 13 pages, the pages are appended at the end
                    int insertPosition = 13;
                    if (insertPosition > targetDoc.Pages.Count + 1)
                        insertPosition = targetDoc.Pages.Count + 1; // append

                    targetDoc.Pages.Insert(insertPosition, tempDoc.Pages);
                }

                // Save the updated document
                targetDoc.Save(outputPath);
                Console.WriteLine($"Pages 2‑5 from '{sourcePath}' inserted into '{targetPath}' at position 13.");
                Console.WriteLine($"Updated PDF saved as '{outputPath}'.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}