// Move Selected Pages Between PDFs
//
// Shows how to move specific pages (3, 5, 7) from a source PDF to a destination PDF and then save
// both modified documents.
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
            // Pages to move (Aspose.Pdf uses 1‑based indexing)
            int[] pagesToMove = new int[] { 3, 5, 7 };

            // Add the selected pages to the destination document, preserving order
            foreach (int pageNum in pagesToMove)
            {
                if (pageNum <= sourceDoc.Pages.Count)
                {
                    // Add a copy of the page to the destination
                    destDoc.Pages.Add(sourceDoc.Pages[pageNum]);
                }
            }

            // Remove the moved pages from the source document.
            // Deleting in descending order prevents index shifting.
            Array.Sort(pagesToMove);
            for (int i = pagesToMove.Length - 1; i >= 0; i--)
            {
                int pageNum = pagesToMove[i];
                if (pageNum <= sourceDoc.Pages.Count)
                {
                    sourceDoc.Pages.Delete(pageNum);
                }
            }

            // Save both modified documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine("Pages moved and both documents saved.");
    }
}