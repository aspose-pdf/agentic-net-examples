// Move PDF Page and Transfer Its MediaBox
//
// Demonstrates moving page 3 from a source PDF to a destination PDF, copying the MediaBox from page
// 8, and saving the modified documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        // Input PDF files
        const string sourcePath = "source.pdf";          // PDF containing page 3 and page 8
        const string destinationPath = "destination.pdf"; // PDF that will receive page 3

        // Output PDF files (can overwrite the originals or use new names)
        const string sourceOutput = "source_modified.pdf";
        const string destinationOutput = "destination_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source document
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Ensure the source has at least 8 pages
            if (sourceDoc.Pages.Count < 8)
            {
                Console.Error.WriteLine("Source PDF must contain at least 8 pages.");
                return;
            }

            // Capture the MediaBox from page 8 (1‑based indexing)
            Aspose.Pdf.Rectangle mediaBoxFromPage8 = sourceDoc.Pages[8].MediaBox;

            // Load the destination document if it exists; otherwise create a new empty PDF
            using (Document destDoc = File.Exists(destinationPath) ? new Document(destinationPath) : new Document())
            {
                // Add page 3 from the source to the destination.
                // This copies the page; we will later remove it from the source.
                destDoc.Pages.Add(sourceDoc.Pages[3]);

                // The newly added page is now the last page in the destination.
                Page movedPage = destDoc.Pages[destDoc.Pages.Count];

                // Assign the captured MediaBox to the moved page.
                movedPage.MediaBox = mediaBoxFromPage8;

                // Remove page 3 from the source document (now that its MediaBox is copied).
                sourceDoc.Pages.Delete(3);

                // Save both documents.
                sourceDoc.Save(sourceOutput);
                destDoc.Save(destinationOutput);
            }
        }

        Console.WriteLine($"Source PDF saved as '{sourceOutput}'.");
        Console.WriteLine($"Destination PDF saved as '{destinationOutput}'.");
    }
}