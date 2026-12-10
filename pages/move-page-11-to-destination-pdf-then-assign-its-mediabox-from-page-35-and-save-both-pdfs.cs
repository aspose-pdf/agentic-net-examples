// Move Page 11 To Destination Pdf Then Assign Its Mediabox From Page 35 And Save Both Pdfs
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Paths – adjust as needed
        const string sourcePath = "source.pdf";
        const string destinationPath = "destination.pdf";

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load source PDF
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Ensure the source has at least 35 pages
            if (sourceDoc.Pages.Count < 35)
            {
                Console.Error.WriteLine("Source PDF must contain at least 35 pages.");
                return;
            }

            // Capture MediaBox from page 35 (1‑based indexing)
            var mediaBoxFromPage35 = sourceDoc.Pages[35].MediaBox;

            // Load or create the destination PDF
            Document destDoc = File.Exists(destinationPath) ? new Document(destinationPath) : new Document();

            // Use using to ensure destDoc is disposed properly
            using (destDoc)
            {
                // Add page 11 from source to destination (this copies the page)
                Page addedPage = destDoc.Pages.Add(sourceDoc.Pages[11]);

                // Assign the captured MediaBox to the added page
                addedPage.MediaBox = mediaBoxFromPage35;

                // Remove the original page from the source document (now that it has been copied)
                sourceDoc.Pages.Delete(11);

                // Save both PDFs
                sourceDoc.Save(sourcePath);          // overwrite source (page 11 removed)
                destDoc.Save(destinationPath);       // save destination with the moved page
            }
        }

        Console.WriteLine("Page moved and MediaBox assigned successfully.");
    }
}
