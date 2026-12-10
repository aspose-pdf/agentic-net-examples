// Insert Empty Page and Move to Another PDF
//
// Demonstrates how to insert a blank page into a PDF, transfer that page to a different PDF
// document, delete it from the original, and save both modified files.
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
        const string destPath   = "dest.pdf";
        const string sourceOut  = "source_modified.pdf";
        const string destOut    = "dest_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load source PDF
        using (Document sourceDoc = new Document(sourcePath))
        {
            // Insert an empty page at index 2 (1‑based indexing)
            // The overload without a Page argument creates a blank page automatically.
            sourceDoc.Pages.Insert(2);

            // Load or create destination PDF
            Document destDoc;
            if (File.Exists(destPath))
            {
                destDoc = new Document(destPath);
            }
            else
            {
                destDoc = new Document(); // creates an empty PDF
            }

            // Move the newly inserted page (now at index 2) to the destination document
            Page pageToMove = sourceDoc.Pages[2];
            destDoc.Pages.Add(pageToMove);
            sourceDoc.Pages.Delete(2);

            // Save both documents
            sourceDoc.Save(sourceOut);
            destDoc.Save(destOut);
        }

        Console.WriteLine($"Source saved as '{sourceOut}'. Destination saved as '{destOut}'.");
    }
}
