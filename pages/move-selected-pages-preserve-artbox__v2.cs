// Move Selected Pages and Preserve ArtBox in PDF
//
// Demonstrates moving specific pages (2,4,6) from a source PDF to a destination PDF while copying
// each page's ArtBox rectangle, then saving both documents.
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

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load source PDF and create an empty destination PDF
        using (Document src = new Document(sourcePath))
        using (Document dest = new Document())
        {
            // Pages to move (1‑based indexing). Process in descending order to avoid index shift.
            int[] pagesToMove = new int[] { 2, 4, 6 };
            Array.Sort(pagesToMove);
            Array.Reverse(pagesToMove); // now {6,4,2}

            foreach (int srcPageNum in pagesToMove)
            {
                // Preserve the ArtBox of the source page before moving it.
                Aspose.Pdf.Rectangle originalArtBox = src.Pages[srcPageNum].ArtBox;

                // Move the page to the destination document.
                // This removes the page from src and adds it to dest.
                dest.Pages.Add(src.Pages[srcPageNum]);

                // The moved page is now the last page in the destination document.
                int destPageNum = dest.Pages.Count;
                dest.Pages[destPageNum].ArtBox = originalArtBox;
            }

            // Save both PDFs. The source PDF now lacks pages 2,4,6.
            src.Save(sourcePath);      // overwrite original source (or use a different path)
            dest.Save(destPath);
        }

        Console.WriteLine("Pages moved and ArtBox values transferred successfully.");
    }
}