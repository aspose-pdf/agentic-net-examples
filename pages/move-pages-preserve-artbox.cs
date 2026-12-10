// Move Pages and Preserve ArtBox Between PDFs
//
// Demonstrates moving pages 4‑6 from a source PDF to a destination PDF while copying each page's
// ArtBox rectangle, then saving both modified documents.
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

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination file not found.");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Store ArtBox rectangles of pages 4,5,6 before moving
            var artBoxes = new Aspose.Pdf.Rectangle[3];
            for (int i = 4; i <= 6; i++)
            {
                // Aspose.Pdf uses 1‑based page indexing
                Page srcPage = sourceDoc.Pages[i];
                artBoxes[i - 4] = srcPage.ArtBox; // keep a copy of the rectangle
                // Add the page to the destination document
                destDoc.Pages.Add(srcPage);
                // After Add the page object now belongs to destDoc; set its ArtBox explicitly
                srcPage.ArtBox = artBoxes[i - 4];
            }

            // Remove the moved pages from the source document (delete in descending order)
            for (int i = 6; i >= 4; i--)
            {
                sourceDoc.Pages.Delete(i);
            }

            // Save both documents
            sourceDoc.Save(sourceOut); // PDF format, default SaveOptions are fine
            destDoc.Save(destOut);
        }

        Console.WriteLine($"Pages moved and ArtBox assigned. Output files: {sourceOut}, {destOut}");
    }
}