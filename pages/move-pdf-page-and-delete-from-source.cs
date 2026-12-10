// Move PDF Page to Another Document and Delete from Source
//
// Demonstrates how to copy a specific page from a source PDF to a new PDF, remove that page from
// the original document, and save both PDFs using Aspose.Pdf.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath      = "source.pdf";      // original PDF
        const string destinationPath = "moved_page.pdf";  // PDF to receive page 5
        const string sourceOutPath   = "source_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document()) // empty target document
        {
            // Aspose.Pdf uses 1‑based page indexing
            const int pageToMove = 5;

            if (sourceDoc.Pages.Count < pageToMove)
            {
                Console.Error.WriteLine($"Source PDF has fewer than {pageToMove} pages.");
                return;
            }

            // Add page 5 to the destination document (this copies the page)
            destDoc.Pages.Add(sourceDoc.Pages[pageToMove]);

            // Delete page 5 from the source document
            sourceDoc.Pages.Delete(pageToMove);

            // Save both documents while the using blocks are still alive
            destDoc.Save(destinationPath);          // saves the PDF with the moved page
            sourceDoc.Save(sourceOutPath);          // saves the source PDF without page 5
        }

        Console.WriteLine($"Page {5} moved to '{destinationPath}' and removed from source. Source saved as '{sourceOutPath}'.");
    }
}