// Move Page Between PDFs
//
// Shows how to move a specific page from a source PDF to a destination PDF and save both modified
// documents using Aspose.Pdf.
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

        // Wrap both documents in using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destPath))
        {
            // Verify that page 2 exists in the source PDF (Aspose.Pdf uses 1‑based indexing)
            if (sourceDoc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Source PDF does not contain a page 2.");
                return;
            }

            // Retrieve page 2 from the source document
            Page pageToMove = sourceDoc.Pages[2];

            // Add the page to the destination document
            destDoc.Pages.Add(pageToMove);

            // Remove the page from the source document
            sourceDoc.Pages.Delete(2);

            // Save the modified documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine("Page 2 moved from source to destination and both files saved.");
    }
}