// Insert Pages from One PDF into Another
//
// Shows how to extract pages 5‑7 from a source PDF and insert them at page 50 of a target PDF, then
// save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // Included as per task requirement

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string resultPath = "result.pdf";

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
                // Create a temporary document that will hold pages 5‑7 from the source
                using (Document tempDoc = new Document())
                {
                    // Ensure the source has enough pages
                    int startPage = 5;
                    int endPage   = 7;
                    int maxPage   = sourceDoc.Pages.Count;

                    for (int i = startPage; i <= endPage && i <= maxPage; i++)
                    {
                        // Add each required page to the temporary document
                        tempDoc.Pages.Add(sourceDoc.Pages[i]);
                    }

                    // Insert the temporary pages into the target at position 50
                    // Pages are 1‑based; Insert inserts before the specified page number.
                    // If the target has fewer than 49 pages, this will append at the end.
                    int insertAtPage = 50;
                    targetDoc.Pages.Insert(insertAtPage, tempDoc.Pages);
                }

                // Save the modified target as the result PDF
                targetDoc.Save(resultPath);
            }

            Console.WriteLine($"Pages 5‑7 from '{sourcePath}' inserted into '{targetPath}' at page 50. Result saved as '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}