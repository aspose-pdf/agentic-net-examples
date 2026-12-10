// Move Page 5 from Source PDF to Destination PDF
//
// Demonstrates how to copy page 5 from a source PDF to another PDF, delete the original page from
// the source, and save both modified documents using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string destPath   = "destination.pdf";
        const string sourceOut  = "source_modified.pdf";
        const string destOut    = "destination_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        if (!File.Exists(destPath))
        {
            Console.Error.WriteLine($"Destination file not found: {destPath}");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Ensure the source PDF has at least 5 pages (Aspose.Pdf uses 1‑based indexing)
            if (sourceDoc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Source PDF does not contain page 5.");
                return;
            }

            // Get the page to move (page index is 1‑based)
            Page pageToMove = sourceDoc.Pages[5];

            // Add the page to the destination document. Pages.Add(Page) creates a copy of the page.
            destDoc.Pages.Add(pageToMove);

            // Delete the original page from the source document.
            sourceDoc.Pages.Delete(5);

            // Save the modified documents.
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine($"Page 5 moved from '{sourcePath}' to '{destPath}'.");
        Console.WriteLine($"Modified source saved as '{sourceOut}'.");
        Console.WriteLine($"Modified destination saved as '{destOut}'.");
    }
}
