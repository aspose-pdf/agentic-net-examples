// Move Selected Pages and Preserve ArtBox between PDFs
//
// Demonstrates moving specific pages (3, 6, 9) from a source PDF to a destination PDF while copying
// each page's ArtBox, then saving both modified documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath      = "source.pdf";
        const string destinationPath = "destination.pdf";
        const string sourceOutPath   = "source_modified.pdf";
        const string destOutPath     = "destination_updated.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destinationPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destinationPath))
        {
            // Pages to move (use descending order to avoid index shift after deletion)
            int[] pagesToMove = { 9, 6, 3 };

            foreach (int srcPageNum in pagesToMove)
            {
                // 1‑based indexing – get the source page
                Page srcPage = sourceDoc.Pages[srcPageNum];

                // Copy the page into the destination document
                Page addedPage = destDoc.Pages.Add(srcPage);

                // Assign the ArtBox of the added page to match the source page
                // Fully qualify Rectangle to avoid ambiguity
                Aspose.Pdf.Rectangle srcArtBox = srcPage.ArtBox;
                addedPage.ArtBox = new Aspose.Pdf.Rectangle(
                    srcArtBox.LLX,
                    srcArtBox.LLY,
                    srcArtBox.URX,
                    srcArtBox.URY);

                // Remove the page from the source document (move operation)
                sourceDoc.Pages.Delete(srcPageNum);
            }

            // Save the modified PDFs
            sourceDoc.Save(sourceOutPath);   // source now without pages 3,6,9
            destDoc.Save(destOutPath);       // destination now contains the moved pages
        }

        Console.WriteLine($"Source saved to '{sourceOutPath}'.");
        Console.WriteLine($"Destination saved to '{destOutPath}'.");
    }
}