// Move PDF Page and Copy MediaBox Using Aspose.Pdf
//
// Demonstrates how to move a page from one PDF to another, copy the MediaBox from another page, and
// save the modified documents using Aspose.Pdf for .NET.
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
        const string sourceOutputPath = "source_modified.pdf";
        const string destinationOutputPath = "destination_modified.pdf";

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

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document srcDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destinationPath))
        {
            // Ensure pages exist (1‑based indexing)
            if (srcDoc.Pages.Count < 9)
            {
                Console.Error.WriteLine("Source PDF must have at least 9 pages.");
                return;
            }

            // Get page 9 from source to copy its MediaBox later
            Page sourcePage9 = srcDoc.Pages[9];

            // Get page 8 from source
            Page pageToMove = srcDoc.Pages[8];

            // Add page 8 to the destination document (appended at the end)
            destDoc.Pages.Add(pageToMove);

            // After adding, retrieve the newly added page in destination
            Page movedPageInDest = destDoc.Pages[destDoc.Pages.Count];

            // Copy MediaBox from source page 9 to the moved page
            movedPageInDest.MediaBox = sourcePage9.MediaBox;

            // Remove page 8 from the source document (now that it has been moved)
            srcDoc.Pages.Delete(8);

            // Save the modified PDFs
            srcDoc.Save(sourceOutputPath);          // Save source after removal
            destDoc.Save(destinationOutputPath);    // Save destination with moved page
        }

        Console.WriteLine("Page moved and MediaBox copied successfully.");
    }
}