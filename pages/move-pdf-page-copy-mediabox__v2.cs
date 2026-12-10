// Move PDF Page and Copy MediaBox from Another Page
//
// Demonstrates moving a page from one PDF to another, assigning its MediaBox from a different page,
// and saving both modified documents using Aspose.Pdf.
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
        const string destOutPath     = "destination_modified.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destinationPath))
        {
            Console.Error.WriteLine("Source or destination file not found.");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal.
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destinationPath))
        {
            // Ensure the source has at least 17 pages.
            if (sourceDoc.Pages.Count < 17)
            {
                Console.Error.WriteLine("Source PDF must contain at least 17 pages.");
                return;
            }

            // Move page 2 from source to destination.
            // Aspose.Pdf uses 1‑based indexing.
            Page pageToMove = sourceDoc.Pages[2];
            // Add a copy of the page to the destination document.
            destDoc.Pages.Add(pageToMove);
            // Remove the original page from the source document.
            sourceDoc.Pages.Delete(2);

            // The moved page is now the last page in the destination document.
            Page movedPage = destDoc.Pages[destDoc.Pages.Count];

            // Assign its MediaBox to be the same as page 17 from the (original) source.
            // Page 17 still exists because we only deleted page 2.
            movedPage.MediaBox = sourceDoc.Pages[17].MediaBox;

            // Save both documents.
            destDoc.Save(destOutPath);   // Save destination PDF.
            sourceDoc.Save(sourceOutPath); // Save modified source PDF.
        }

        Console.WriteLine("Page moved and MediaBox assigned. PDFs saved.");
    }
}