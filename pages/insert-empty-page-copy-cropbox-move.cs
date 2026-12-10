// Insert Empty Page, Copy CropBox, and Move Between PDFs
//
// Shows how to insert a blank page at a specific index, copy its CropBox from another page,
// transfer the page to a different PDF, and save both documents.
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
        const string destPath   = "destination.pdf";
        const string sourceOut  = "source_modified.pdf";
        const string destOut    = "destination_modified.pdf";

        // Verify input files exist
        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Open both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destPath))
        {
            // Ensure the source has at least 5 pages (for CropBox reference)
            if (sourceDoc.Pages.Count < 5)
            {
                Console.Error.WriteLine("Source PDF must contain at least 5 pages.");
                return;
            }

            // Insert a new empty page at index 10 (1‑based indexing).
            // If the document has fewer than 10 pages, the page will be appended at the end.
            int insertIndex = 10;
            // Adjust index if it exceeds the allowed range (Count + 1)
            if (insertIndex > sourceDoc.Pages.Count + 1)
                insertIndex = sourceDoc.Pages.Count + 1;

            // Pages.Insert returns the newly created blank page.
            Page newPage = sourceDoc.Pages.Insert(insertIndex);

            // Copy the CropBox from page 5 to the newly inserted page.
            // Use a new Rectangle instance to avoid reference sharing.
            Rectangle srcCrop = sourceDoc.Pages[5].CropBox;
            if (srcCrop != null)
                newPage.CropBox = new Rectangle(srcCrop.LLX, srcCrop.LLY, srcCrop.URX, srcCrop.URY);

            // Move the newly inserted page to the destination document.
            // Add it to the destination (appended at the end).
            destDoc.Pages.Add(newPage);

            // Remove the page from the source document (now at the original insert index).
            sourceDoc.Pages.Delete(insertIndex);

            // Save both documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine($"Source PDF saved as '{sourceOut}'.");
        Console.WriteLine($"Destination PDF saved as '{destOut}'.");
    }
}
