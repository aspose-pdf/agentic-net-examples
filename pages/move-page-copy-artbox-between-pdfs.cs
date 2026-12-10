// Move Page and Copy ArtBox Between PDFs
//
// Demonstrates how to move a specific page from one PDF to another and copy the ArtBox from a
// different page to the moved page, then save both documents.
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

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document srcDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destinationPath))
        {
            // Ensure the source PDF has at least 11 pages (1‑based indexing)
            if (srcDoc.Pages.Count < 11)
            {
                Console.Error.WriteLine("Source PDF must contain at least 11 pages.");
                return;
            }

            // Get the page to move (page 10) and the page providing the ArtBox (page 11)
            Page pageToMove = srcDoc.Pages[10];
            Page pageWithArtBox = srcDoc.Pages[11];

            // Add the page to the destination document (appended at the end)
            destDoc.Pages.Add(pageToMove);

            // Remove the page from the source document
            srcDoc.Pages.Delete(10);

            // Copy the ArtBox from page 11 to the newly added page in the destination
            // The newly added page is the last page in destDoc
            Page movedPageInDest = destDoc.Pages[destDoc.Pages.Count];
            Aspose.Pdf.Rectangle artBox = pageWithArtBox.ArtBox;
            movedPageInDest.ArtBox = artBox;

            // Save the modified PDFs
            srcDoc.Save(sourceOutput);
            destDoc.Save(destinationOutput);
        }

        Console.WriteLine($"Source PDF saved as '{sourceOutput}'.");
        Console.WriteLine($"Destination PDF saved as '{destinationOutput}'.");
    }
}