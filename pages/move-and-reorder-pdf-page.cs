// Move and Reorder PDF Page Using Aspose.Pdf
//
// Shows how to extract page 6 from a source PDF, insert it into a destination PDF at position 2,
// and save both modified documents.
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
            Console.Error.WriteLine("One or both input files were not found.");
            return;
        }

        // Load both PDFs; nested using ensures deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Verify source has at least 6 pages (Aspose.Pdf uses 1‑based indexing)
            if (sourceDoc.Pages.Count < 6)
            {
                Console.Error.WriteLine("Source PDF does not contain a page 6.");
                return;
            }

            // Extract page 6 from the source document
            Page pageToMove = sourceDoc.Pages[6];

            // Remove the extracted page from the source document
            sourceDoc.Pages.Delete(6);

            // Insert the page into the destination document at index 2
            // Insert places the page as the new page 2, shifting existing pages forward
            destDoc.Pages.Insert(2, pageToMove);

            // Save the modified PDFs
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine("Page moved and PDFs saved successfully.");
    }
}