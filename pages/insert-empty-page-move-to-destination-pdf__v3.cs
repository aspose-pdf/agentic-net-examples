// Insert Empty Page and Move It to Destination PDF
//
// Demonstrates inserting a blank page into a PDF, copying its MediaBox from another page, moving
// the page to a separate destination document, and saving both PDFs.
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

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Ensure there are at least two pages to copy the MediaBox from
            if (sourceDoc.Pages.Count < 2)
            {
                Console.Error.WriteLine("Source PDF must contain at least 2 pages.");
                return;
            }

            // Insert an empty page at index 4 (1‑based). The Insert overload creates a blank page.
            Page emptyPage = sourceDoc.Pages.Insert(4);

            // Copy MediaBox from page 2 (1‑based indexing)
            emptyPage.MediaBox = sourceDoc.Pages[2].MediaBox;

            // Create (or load) the destination PDF
            using (Document destDoc = new Document())
            {
                // Move the newly inserted page (page 4) to the destination document.
                // Adding creates a copy; the original remains in the source document.
                destDoc.Pages.Add(sourceDoc.Pages[4]);

                // Save both PDFs
                sourceDoc.Save("source_modified.pdf"); // source with the inserted page
                destDoc.Save(destPath);                // destination containing the moved page
            }
        }

        Console.WriteLine("Operation completed successfully.");
    }
}
