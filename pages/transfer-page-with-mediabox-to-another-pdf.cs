// Transfer Page with MediaBox to Another PDF
//
// Demonstrates adding an empty page, copying its MediaBox from a specific source page, moving the
// page to a new PDF document, and saving both the modified source and destination PDFs.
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
        const string sourceOutputPath = "source_modified.pdf";
        const string destOutputPath = "destination.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Open source PDF and create an empty destination PDF.
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document())
        {
            // Ensure the source PDF has at least 24 pages.
            if (sourceDoc.Pages.Count < 24)
            {
                Console.Error.WriteLine("Source PDF must contain at least 24 pages.");
                return;
            }

            // Add an empty page at the end of the source document.
            Page newPage = sourceDoc.Pages.Add();

            // Copy MediaBox from page 24 (1‑based indexing).
            newPage.MediaBox = sourceDoc.Pages[24].MediaBox;

            // Insert the newly created page into the destination document.
            // Insert expects the position (1‑based) and the Page instance.
            destDoc.Pages.Insert(destDoc.Pages.Count + 1, newPage);

            // Remove the page from the source document.
            sourceDoc.Pages.Delete(newPage.Number);

            // Save both PDFs.
            sourceDoc.Save(sourceOutputPath);
            destDoc.Save(destOutputPath);
        }

        Console.WriteLine($"Source PDF saved as '{sourceOutputPath}'.");
        Console.WriteLine($"Destination PDF saved as '{destOutputPath}'.");
    }
}
