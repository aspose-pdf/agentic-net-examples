// Move Selected Pages Between PDFs and Preserve ArtBox
//
// Demonstrates moving specific pages (2, 4, 6) from a source PDF to a destination PDF, copying each
// page's ArtBox rectangle, and saving the modified documents.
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

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Pages to move (original numbers). Process in descending order to avoid index shift.
            int[] pagesToMove = new int[] { 6, 4, 2 };

            foreach (int srcPageNum in pagesToMove)
            {
                // Ensure the source page exists
                if (srcPageNum < 1 || srcPageNum > sourceDoc.Pages.Count)
                {
                    Console.Error.WriteLine($"Page {srcPageNum} does not exist in source PDF.");
                    continue;
                }

                // Get the source page (1‑based indexing)
                Page srcPage = sourceDoc.Pages[srcPageNum];

                // Clone the page into the destination document
                // Adding the page copies its content but does not remove it from the source.
                destDoc.Pages.Add(srcPage);

                // The newly added page is the last page in the destination collection
                Page destPage = destDoc.Pages[destDoc.Pages.Count];

                // Copy the ArtBox rectangle from source to destination page
                // Use fully qualified type to avoid ambiguity
                Aspose.Pdf.Rectangle artBox = srcPage.ArtBox;
                destPage.ArtBox = new Aspose.Pdf.Rectangle(artBox.LLX, artBox.LLY, artBox.URX, artBox.URY);

                // Remove the page from the source document after it has been copied
                sourceDoc.Pages.Delete(srcPageNum);
            }

            // Save both documents
            sourceDoc.Save(sourceOut);   // source now without pages 2,4,6
            destDoc.Save(destOut);       // destination now contains the moved pages with copied ArtBox
        }

        Console.WriteLine($"Processing complete. Saved '{sourceOut}' and '{destOut}'.");
    }
}