// Transfer Blank Page with TrimBox Between PDFs
//
// Demonstrates adding an empty page, copying its TrimBox from page 7, moving the page to another
// PDF, and saving both documents.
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

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(destPath))
        {
            Console.Error.WriteLine($"Destination file not found: {destPath}");
            return;
        }

        // Load both PDFs; using ensures deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Verify source has at least 7 pages (1‑based indexing)
            if (sourceDoc.Pages.Count < 7)
            {
                Console.Error.WriteLine("Source PDF must contain at least 7 pages.");
                return;
            }

            // Append a blank page to the source document
            Page newPage = sourceDoc.Pages.Add();

            // Copy TrimBox from page 7
            Aspose.Pdf.Rectangle trimFromPage7 = sourceDoc.Pages[7].TrimBox;

            // Apply the same TrimBox to the newly added page
            newPage.TrimBox = new Aspose.Pdf.Rectangle(
                trimFromPage7.LLX,
                trimFromPage7.LLY,
                trimFromPage7.URX,
                trimFromPage7.URY);

            // The new page is the last page in the source document
            int newPageNumber = sourceDoc.Pages.Count;

            // Move the new page to the destination document
            // Add copies the page into the destination
            destDoc.Pages.Add(sourceDoc.Pages[newPageNumber]);

            // Delete the page from the source to complete the move
            sourceDoc.Pages.Delete(newPageNumber);

            // Save both PDFs
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine("Empty page transferred and PDFs saved successfully.");
    }
}