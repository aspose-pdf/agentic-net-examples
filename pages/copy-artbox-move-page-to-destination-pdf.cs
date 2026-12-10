// Copy ArtBox from Page 25 to New Page and Move to Destination PDF
//
// Demonstrates adding an empty page, copying the ArtBox rectangle from page 25, and moving that
// page into a separate destination PDF using Aspose.Pdf.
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

        // Load the source PDF inside a using block for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Verify that page 25 exists (Aspose.Pdf uses 1‑based indexing)
            if (sourceDoc.Pages.Count < 25)
            {
                Console.Error.WriteLine("Source PDF has fewer than 25 pages.");
                return;
            }

            // Add an empty page at the end of the source document
            Page newPage = sourceDoc.Pages.Add();

            // Copy the ArtBox rectangle from page 25 to the newly added page
            Aspose.Pdf.Rectangle sourceArtBox = sourceDoc.Pages[25].ArtBox;
            newPage.ArtBox = sourceArtBox;

            // Create the destination PDF and move the new page into it
            using (Document destDoc = new Document())
            {
                // Adding the page to the destination document removes it from the source
                destDoc.Pages.Add(newPage);

                // Save the destination PDF
                destDoc.Save(destPath);
            }

            // Save the modified source PDF (now without the moved page)
            sourceDoc.Save("source_modified.pdf");
        }

        Console.WriteLine("Empty page copied and moved successfully.");
    }
}