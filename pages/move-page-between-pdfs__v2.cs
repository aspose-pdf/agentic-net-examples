// Move a Page Between PDFs Using Aspose.Pdf
//
// Shows how to extract page 4 from a source PDF, delete it, and append it to another PDF, then save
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
            // Verify source has at least 4 pages (Aspose.Pdf uses 1‑based indexing)
            if (sourceDoc.Pages.Count < 4)
            {
                Console.Error.WriteLine("Source PDF does not contain page 4.");
                return;
            }

            // Extract page 4 from the source document
            Page pageToMove = sourceDoc.Pages[4];

            // Remove page 4 from the source document
            sourceDoc.Pages.Delete(4);

            // Append the extracted page to the end of the destination document
            destDoc.Pages.Add(pageToMove);

            // Save the updated documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine("Page 4 moved successfully.");
    }
}