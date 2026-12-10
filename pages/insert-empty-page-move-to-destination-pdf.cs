// Insert Empty Page and Move to Destination PDF
//
// Demonstrates inserting a blank page at a specific index in a source PDF, moving that page to
// another PDF (creating the destination if it does not exist), and saving both modified documents.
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

        // Load existing destination PDF if it exists; otherwise create an empty document.
        Document destinationDoc = File.Exists(destPath) ? new Document(destPath) : new Document();

        // Wrap both documents in using blocks for deterministic disposal.
        using (Document sourceDoc = new Document(sourcePath))
        using (destinationDoc)
        {
            // Insert an empty page at index 3 (Aspose.Pdf uses 1‑based indexing).
            sourceDoc.Pages.Insert(3);

            // Retrieve the newly inserted page.
            Page pageToMove = sourceDoc.Pages[3];

            // Add the page to the destination document.
            destinationDoc.Pages.Add(pageToMove);

            // Remove the page from the source document (move operation).
            sourceDoc.Pages.Delete(3);

            // Save the modified documents.
            sourceDoc.Save(sourceOut);
            destinationDoc.Save(destOut);
        }

        Console.WriteLine($"Source PDF saved as '{sourceOut}'.");
        Console.WriteLine($"Destination PDF saved as '{destOut}'.");
    }
}
