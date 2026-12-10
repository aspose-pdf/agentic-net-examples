// Move a PDF Page to Another Document and Delete It
//
// Demonstrates how to extract page 7 from a source PDF, save it into a new PDF, and then delete the
// original page from the source document.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath      = "source.pdf";          // original PDF
        const string destPath        = "moved_page.pdf";      // PDF that will receive page 7
        const string sourceOutPath   = "source_updated.pdf";  // source PDF after deletion

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load source PDF and create an empty destination PDF.
        // Both documents are wrapped in using blocks for deterministic disposal.
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document())
        {
            // Document() creates a default blank page; remove it so the destination starts empty.
            if (destDoc.Pages.Count > 0)
                destDoc.Pages.Delete(1);   // 1‑based indexing

            // Add page 7 from the source to the destination.
            // Pages are 1‑based, so index 7 is the seventh page.
            destDoc.Pages.Add(sourceDoc.Pages[7]);

            // Delete the original page 7 from the source document.
            sourceDoc.Pages.Delete(7);

            // Save the modified source PDF.
            sourceDoc.Save(sourceOutPath);

            // Save the destination PDF that now contains the moved page.
            destDoc.Save(destPath);
        }

        Console.WriteLine("Page 7 moved to a new PDF and source PDF updated.");
    }
}