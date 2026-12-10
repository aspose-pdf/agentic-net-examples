// Insert Empty Page, Copy BleedBox, and Transfer Between PDFs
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
            Console.Error.WriteLine("Input files not found.");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Insert an empty page at index 9 (1‑based indexing). The overload without a Page argument creates a blank page.
            Page newPage = sourceDoc.Pages.Insert(9);

            // Copy BleedBox from page 23 to the newly inserted page (if page 23 exists)
            if (sourceDoc.Pages.Count >= 23)
            {
                Rectangle bleed = sourceDoc.Pages[23].BleedBox;
                newPage.BleedBox = new Rectangle(bleed.LLX, bleed.LLY, bleed.URX, bleed.URY);
            }

            // Move the new page to the destination document. Add(page) removes it from the source automatically.
            destDoc.Pages.Add(newPage);

            // Save both documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine($"Source saved to '{sourceOut}'.");
        Console.WriteLine($"Destination saved to '{destOut}'.");
    }
}
