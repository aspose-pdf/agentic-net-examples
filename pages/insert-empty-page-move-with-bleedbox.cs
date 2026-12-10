// Insert Empty Page and Transfer with BleedBox
//
// Demonstrates how to insert a blank page into a PDF, copy its BleedBox from another page, move the
// page to a different document, and save both PDFs.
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
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both documents inside using blocks (lifecycle rule)
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Insert an empty page at index 5 (1‑based indexing).
            // Pages.Insert(int) creates a blank page automatically.
            sourceDoc.Pages.Insert(5);

            // Retrieve the newly inserted page (now at index 5).
            Page movedPage = sourceDoc.Pages[5];

            // Copy BleedBox from page 41 of the source document, if it exists.
            if (sourceDoc.Pages.Count >= 41)
            {
                movedPage.BleedBox = sourceDoc.Pages[41].BleedBox;
            }
            else
            {
                Console.Error.WriteLine("Source PDF does not contain page 41; BleedBox not set.");
            }

            // Add (move) the page to the destination document.
            // Adding a Page object to another Document removes it from the original document.
            destDoc.Pages.Add(movedPage);

            // Save both PDFs.
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine("Operation completed. Modified PDFs saved.");
    }
}
