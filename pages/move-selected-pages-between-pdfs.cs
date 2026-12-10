// Move Selected Pages Between PDFs
//
// Shows how to copy specific pages (2, 4, 6) from a source PDF to a destination PDF, delete those
// pages from the source, and save both documents.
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
        const string destinationPath = "destination.pdf";
        const string sourceOutput = "source_modified.pdf";
        const string destinationOutput = "destination_modified.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destinationPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Lifecycle rule: wrap both Document objects in using blocks
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destinationPath))
        {
            // Pages to move (Aspose.Pdf uses 1‑based indexing)
            int[] pagesToMove = { 2, 4, 6 };

            // Copy selected pages to the destination document
            foreach (int pageNumber in pagesToMove)
            {
                if (pageNumber <= sourceDoc.Pages.Count)
                {
                    // Adding a Page from one Document to another clones it automatically
                    destDoc.Pages.Add(sourceDoc.Pages[pageNumber]);
                }
            }

            // Delete the moved pages from the source document.
            // Deleting in descending order prevents index shifting.
            Array.Sort(pagesToMove);
            for (int i = pagesToMove.Length - 1; i >= 0; i--)
            {
                int pageNumber = pagesToMove[i];
                if (pageNumber <= sourceDoc.Pages.Count)
                {
                    sourceDoc.Pages.Delete(pageNumber);
                }
            }

            // Save both documents while the using blocks are still active
            sourceDoc.Save(sourceOutput);
            destDoc.Save(destinationOutput);
        }

        Console.WriteLine("Pages 2,4,6 moved successfully; both PDFs saved.");
    }
}