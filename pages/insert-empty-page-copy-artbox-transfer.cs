// Insert Empty Page, Copy ArtBox, and Transfer Between PDFs
//
// Demonstrates inserting a blank page at a specific index, copying the ArtBox from another page,
// moving the page to a different PDF, and saving both documents.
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

        // Open both documents inside using blocks for deterministic disposal
        using (Document src = new Document(sourcePath))
        using (Document dest = new Document(destPath))
        {
            // Ensure the source PDF has at least 3 pages for ArtBox copy
            if (src.Pages.Count < 3)
            {
                Console.Error.WriteLine("Source PDF must contain at least 3 pages.");
                return;
            }

            // Insert an empty page at index 7 (1‑based indexing)
            // The overload without a Page argument creates a blank page automatically.
            src.Pages.Insert(7);
            Page emptyPage = src.Pages[7]; // reference to the newly inserted page

            // Copy the ArtBox from page 3 to the newly inserted page
            Aspose.Pdf.Rectangle artBoxFromPage3 = src.Pages[3].ArtBox;
            emptyPage.ArtBox = new Aspose.Pdf.Rectangle(
                artBoxFromPage3.LLX,
                artBoxFromPage3.LLY,
                artBoxFromPage3.URX,
                artBoxFromPage3.URY);

            // Move the inserted page to the destination PDF
            // Adding the page to the destination copies it; then delete it from the source.
            dest.Pages.Add(emptyPage);
            src.Pages.Delete(7);

            // Save both PDFs
            src.Save(sourceOut);
            dest.Save(destOut);
        }

        Console.WriteLine($"Source PDF saved as '{sourceOut}'.");
        Console.WriteLine($"Destination PDF saved as '{destOut}'.");
    }
}
