// Move a PDF Page Between Documents and Delete It
//
// Demonstrates how to copy a specific page from a source PDF to a destination PDF, remove it from
// the source, and save both updated documents using Aspose.Pdf.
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
        const string sourceOut  = "source_updated.pdf";
        const string destOut    = "destination_updated.pdf";

        // Verify input files exist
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

        // Load both PDFs inside using blocks (lifecycle rule)
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Aspose.Pdf uses 1‑based page indexing (global rule)
            const int pageNumber = 7;

            // Ensure the source PDF actually contains the requested page
            if (pageNumber < 1 || pageNumber > sourceDoc.Pages.Count)
            {
                Console.Error.WriteLine($"Source PDF does not contain page {pageNumber}.");
                return;
            }

            // Copy page 7 from source to destination
            Page pageToMove = sourceDoc.Pages[pageNumber];
            destDoc.Pages.Add(pageToMove);

            // Delete page 7 from the source document
            sourceDoc.Pages.Delete(pageNumber);

            // Save the modified documents (target stays alive until Save completes)
            destDoc.Save(destOut);
            sourceDoc.Save(sourceOut);
        }

        Console.WriteLine("Page 7 moved from source to destination and both PDFs saved.");
    }
}