// Move Selected Pages and Preserve ArtBox in PDF
//
// Demonstrates moving specific pages from a source PDF to a new PDF, copying each page's ArtBox,
// and then removing the moved pages from the original document.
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
        const string sourceModifiedPath = "source_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Pages to move (1‑based indexing)
        int[] pagesToMove = { 3, 5, 7 };

        // Load source PDF and create an empty destination PDF
        using (Document srcDoc = new Document(sourcePath))
        using (Document destDoc = new Document())
        {
            // Copy each specified page to the destination document
            foreach (int pageNum in pagesToMove)
            {
                // Ensure the page exists
                if (pageNum < 1 || pageNum > srcDoc.Pages.Count)
                {
                    Console.Error.WriteLine($"Page {pageNum} is out of range.");
                    continue;
                }

                // Source page
                Page srcPage = srcDoc.Pages[pageNum];

                // Add a copy of the source page to the destination document
                destDoc.Pages.Add(srcPage);

                // The newly added page is the last page in the destination
                Page destPage = destDoc.Pages[destDoc.Pages.Count];

                // Assign the ArtBox of the destination page to match the source page
                destPage.ArtBox = srcPage.ArtBox;
            }

            // Remove the moved pages from the source document.
            // Deleting in descending order prevents index shifting.
            Array.Sort(pagesToMove);
            for (int i = pagesToMove.Length - 1; i >= 0; i--)
            {
                int pageNum = pagesToMove[i];
                if (pageNum >= 1 && pageNum <= srcDoc.Pages.Count)
                {
                    srcDoc.Pages.Delete(pageNum);
                }
            }

            // Save both PDFs
            destDoc.Save(destPath);
            srcDoc.Save(sourceModifiedPath);
        }

        Console.WriteLine($"Pages moved and saved to '{destPath}'.");
        Console.WriteLine($"Source PDF updated and saved to '{sourceModifiedPath}'.");
    }
}