// Move Pages Between PDFs and Delete from Source
//
// Shows how to extract pages 7‑9 from a source PDF, append them to another PDF, remove the original
// pages, and save both updated documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string destPath   = "destination.pdf";
        const string sourceOut  = "source_updated.pdf";
        const string destOut    = "destination_updated.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination file not found.");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // -----------------------------------------------------------------
            // 1. Collect the pages (7‑9) that need to be moved.
            // -----------------------------------------------------------------
            var pagesToMove = new List<Page>();
            for (int i = 7; i <= 9; i++)
            {
                // PageCollection is 1‑based, so index i is valid.
                pagesToMove.Add(sourceDoc.Pages[i]);
            }

            // -----------------------------------------------------------------
            // 2. Append the collected pages to the destination document.
            //    Adding the Page object inserts a copy into the destination.
            // -----------------------------------------------------------------
            foreach (Page pg in pagesToMove)
            {
                // Insert at the end of the destination document.
                destDoc.Pages.Add(pg);
            }

            // -----------------------------------------------------------------
            // 3. Remove the original pages from the source document.
            //    Deleting from highest to lowest index prevents index shifting.
            // -----------------------------------------------------------------
            for (int i = 9; i >= 7; i--)
            {
                sourceDoc.Pages.Delete(i);
            }

            // -----------------------------------------------------------------
            // 4. Save the modified documents.
            // -----------------------------------------------------------------
            sourceDoc.Save(sourceOut);   // PDF format (default)
            destDoc.Save(destOut);       // PDF format (default)
        }

        Console.WriteLine($"Pages 7‑9 moved from '{sourcePath}' to '{destPath}'.");
        Console.WriteLine($"Updated source saved as '{sourceOut}'.");
        Console.WriteLine($"Updated destination saved as '{destOut}'.");
    }
}
