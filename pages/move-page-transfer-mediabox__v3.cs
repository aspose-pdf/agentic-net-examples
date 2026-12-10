// Move Page and Transfer MediaBox Between PDFs
//
// Demonstrates moving the first page from a source PDF to a new document and assigning its MediaBox
// to match that of page 16, then saving both PDFs.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string sourcePath = "source.pdf";
        const string destPath   = "dest.pdf";
        const string sourceOut  = "source_modified.pdf";
        const string destOut    = "dest_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF and create an empty destination PDF
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document())
        {
            // Capture the MediaBox of page 16 (1‑based indexing)
            // Ensure the source has at least 16 pages
            if (sourceDoc.Pages.Count < 16)
            {
                Console.Error.WriteLine("Source PDF does not contain 16 pages.");
                return;
            }

            Page page16 = sourceDoc.Pages[16];
            // Clone the rectangle to avoid referencing the original object
            Aspose.Pdf.Rectangle mediaBoxCopy = new Aspose.Pdf.Rectangle(
                page16.MediaBox.LLX,
                page16.MediaBox.LLY,
                page16.MediaBox.URX,
                page16.MediaBox.URY);

            // Move page 1 from source to destination
            Page page1 = sourceDoc.Pages[1];
            destDoc.Pages.Add(page1);   // Adds the page to destination
            sourceDoc.Pages.Delete(1);  // Removes it from the source

            // The moved page is now the first page in the destination document
            Page movedPage = destDoc.Pages[1];
            movedPage.MediaBox = mediaBoxCopy; // Assign the MediaBox from page 16

            // Save both documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine($"Source PDF saved as '{sourceOut}'.");
        Console.WriteLine($"Destination PDF saved as '{destOut}'.");
    }
}