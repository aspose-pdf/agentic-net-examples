// Move PDF Pages and Preserve ArtBox
//
// Demonstrates moving selected pages from a source PDF to a destination PDF while copying each
// page's ArtBox rectangle, then saving both modified documents.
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
            // Pages to move (1‑based indexing)
            int[] pagesToMove = { 2, 5, 8 };

            // Process in descending order to avoid index shift after deletions
            Array.Sort(pagesToMove);
            Array.Reverse(pagesToMove);

            foreach (int srcPageNum in pagesToMove)
            {
                // Capture the ArtBox from the source page
                Aspose.Pdf.Rectangle artBox = sourceDoc.Pages[srcPageNum].ArtBox;

                // Add the page to the destination document
                destDoc.Pages.Add(sourceDoc.Pages[srcPageNum]);

                // The newly added page is the last one in the destination collection
                int destPageNum = destDoc.Pages.Count;
                destDoc.Pages[destPageNum].ArtBox = artBox;

                // Remove the page from the source document
                sourceDoc.Pages.Delete(srcPageNum);
            }

            // Save the modified PDFs
            sourceDoc.Save(sourceOut);   // saves as PDF
            destDoc.Save(destOut);       // saves as PDF
        }

        Console.WriteLine($"Pages moved and ArtBox transferred.");
        Console.WriteLine($"Modified source saved as '{sourceOut}'.");
        Console.WriteLine($"Modified destination saved as '{destOut}'.");
    }
}