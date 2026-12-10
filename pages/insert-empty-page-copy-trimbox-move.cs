// Insert Empty Page, Copy TrimBox, and Move Between PDFs
//
// Shows how to insert an empty page into a PDF, copy its TrimBox from another page, move the page
// to a different document, and save both PDFs.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations; // not needed but harmless

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string destPath   = "dest.pdf";
        const string outSource  = "source_modified.pdf";
        const string outDest    = "dest_modified.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document srcDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destPath))
        {
            // Insert an empty page at index 8 (1‑based indexing)
            // Pages.Insert returns the newly created Page object
            Page newPage = srcDoc.Pages.Insert(8);

            // Copy TrimBox from page 22 (also 1‑based)
            Page referencePage = srcDoc.Pages[22];
            newPage.TrimBox = referencePage.TrimBox; // TrimBox is a Rectangle

            // Move the newly inserted page to the destination document
            // Add the page to the destination; this also removes it from the source
            destDoc.Pages.Add(newPage);

            // After moving, the source document no longer contains the page at index 8,
            // so no further deletion is required.

            // Save both PDFs
            srcDoc.Save(outSource);   // saves the source PDF without the moved page
            destDoc.Save(outDest);    // saves the destination PDF with the added page
        }

        Console.WriteLine($"Source saved as '{outSource}'.");
        Console.WriteLine($"Destination saved as '{outDest}'.");
    }
}