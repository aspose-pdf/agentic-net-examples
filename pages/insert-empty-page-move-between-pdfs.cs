// Insert Empty Page and Move It Between PDFs
//
// Demonstrates how to insert a blank page into a source PDF, transfer that page to another PDF, and
// then remove it from the original document, saving both PDFs.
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

        // Load the source PDF inside a using block (lifecycle rule)
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Insert an empty page at index 5 (1‑based indexing).
            // The overload without a Page argument creates a blank page automatically.
            sourceDoc.Pages.Insert(5);

            // Capture the inserted page reference (it is now at index 5)
            Page pageToMove = sourceDoc.Pages[5];

            // Load or create the destination PDF
            Document destDoc;
            if (File.Exists(destPath))
            {
                destDoc = new Document(destPath);
            }
            else
            {
                // Create a new empty PDF if destination does not exist
                destDoc = new Document();
            }

            // Ensure destination document is disposed properly
            using (destDoc)
            {
                // Add the moved page to the destination document
                // Pages.Add(Page) adds an existing page instance to the collection.
                destDoc.Pages.Add(pageToMove);

                // Save the modified destination PDF
                destDoc.Save(destOut);
            }

            // Remove the page from the source document after it has been added to the destination
            sourceDoc.Pages.Delete(5);

            // Save the modified source PDF (now without the moved page)
            sourceDoc.Save(sourceOut);
        }

        Console.WriteLine($"Source PDF saved to '{sourceOut}'.");
        Console.WriteLine($"Destination PDF saved to '{destOut}'.");
    }
}
