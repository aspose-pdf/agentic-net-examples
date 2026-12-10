// Insert Empty Page, Set ArtBox, and Move to Another PDF
//
// Demonstrates how to insert an empty page into a source PDF, assign its ArtBox from another page,
// move the page to a destination PDF, and save both documents.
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
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document srcDoc = new Document(sourcePath))
        using (Document dstDoc = new Document(destinationPath))
        {
            // Insert an empty page at index 2 (Aspose.Pdf uses 1‑based indexing)
            Page emptyPage = srcDoc.Pages.Insert(2);

            // Assign the ArtBox of the new page from page 40 of the source document
            if (srcDoc.Pages.Count >= 40)
            {
                // Fully qualified Rectangle to avoid ambiguity
                Aspose.Pdf.Rectangle artBoxFromPage40 = srcDoc.Pages[40].ArtBox;
                emptyPage.ArtBox = artBoxFromPage40;
            }
            else
            {
                Console.WriteLine("Source PDF has fewer than 40 pages; ArtBox not set.");
            }

            // Move the newly created page to the destination PDF
            dstDoc.Pages.Add(emptyPage);   // adds the page to the destination
            srcDoc.Pages.Delete(2);        // removes it from the source (now a move)

            // Save both documents
            srcDoc.Save(sourceOutPath);    // saves the source PDF without the moved page
            dstDoc.Save(destOutPath);      // saves the destination PDF with the moved page
        }

        Console.WriteLine($"Source saved to '{sourceOutPath}'.");
        Console.WriteLine($"Destination saved to '{destOutPath}'.");
    }
}