// Move Pages and Preserve CropBox Between PDFs
//
// Demonstrates moving specific pages from a source PDF to a destination PDF while copying each
// page's CropBox, then saving the modified documents.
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
        const string destinationPath = "destination.pdf";
        const string sourceOutput = "source_modified.pdf";
        const string destinationOutput = "destination_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        if (!File.Exists(destinationPath))
        {
            Console.Error.WriteLine($"Destination file not found: {destinationPath}");
            return;
        }

        // Pages to move (1‑based indexing)
        int[] pagesToMove = { 8, 9, 10 };

        // Wrap both documents in using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destinationPath))
        {
            // Process from highest to lowest page number to avoid index shift after deletions
            for (int i = pagesToMove.Length - 1; i >= 0; i--)
            {
                int srcPageNumber = pagesToMove[i];

                // Retrieve the source page
                Page srcPage = sourceDoc.Pages[srcPageNumber];

                // Add the page to the destination document (appended at the end)
                destDoc.Pages.Add(srcPage);

                // The newly added page is the last page in the destination collection
                Page destPage = destDoc.Pages[destDoc.Pages.Count];

                // Copy the CropBox from source to destination page
                // Use fully qualified Aspose.Pdf.Rectangle to avoid ambiguity
                destPage.CropBox = new Aspose.Pdf.Rectangle(
                    srcPage.CropBox.LLX,
                    srcPage.CropBox.LLY,
                    srcPage.CropBox.URX,
                    srcPage.CropBox.URY);

                // Remove the page from the source document
                sourceDoc.Pages.Delete(srcPageNumber);
            }

            // Save the modified documents
            sourceDoc.Save(sourceOutput);
            destDoc.Save(destinationOutput);
        }

        Console.WriteLine($"Source PDF saved as '{sourceOutput}'.");
        Console.WriteLine($"Destination PDF saved as '{destinationOutput}'.");
    }
}