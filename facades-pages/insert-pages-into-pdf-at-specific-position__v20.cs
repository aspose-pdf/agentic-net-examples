// Insert Pages from One PDF into Another at a Specific Position
//
// Demonstrates how to extract pages 4‑8 from a source PDF and insert them into a target PDF at page
// 43 using Aspose.Pdf.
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
        const string outputPath   = "updated.pdf";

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
                // Load the source document (the one providing pages 4‑8)
                using (Document sourceDoc = new Document(sourcePath))
                {
                    // Create a temporary document that will hold only pages 4‑8
                    using (Document tempDoc = new Document())
                    {
                        // Aspose.Pdf uses 1‑based page indexing
                        for (int pageNum = 4; pageNum <= 8 && pageNum <= sourceDoc.Pages.Count; pageNum++)
                        {
                            // Add the selected page to the temporary document
                            tempDoc.Pages.Add(sourceDoc.Pages[pageNum]);
                        }

                        // Insert the temporary pages into the target document at page 43
                        // Insert(pageNumber, sourcePages) inserts before the specified page number
                        // If pageNumber is greater than the current page count, pages are appended
                        int insertAt = 43;
                        if (insertAt > targetDoc.Pages.Count + 1)
                            insertAt = targetDoc.Pages.Count + 1; // append if out of range

                        targetDoc.Pages.Insert(insertAt, tempDoc.Pages);
                    }
                }

                // Save the updated document
                targetDoc.Save(outputPath);
            }

            Console.WriteLine($"Pages 4‑8 from '{sourcePath}' inserted into '{targetPath}' at page 43.");
            Console.WriteLine($"Updated file saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}