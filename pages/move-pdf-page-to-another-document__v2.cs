// Move PDF Page to Another Document and Delete Original
//
// Demonstrates how to extract a specific page from a source PDF, add it to a destination PDF,
// remove it from the source, and save both updated documents using Aspose.Pdf.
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
        const string updatedSource = "source_updated.pdf";
        const string updatedDest = "destination_updated.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destinationPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both PDFs inside nested using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destinationPath))
        {
            // Page numbers are 1‑based in Aspose.Pdf.
            const int pageToMove = 3;

            // Retrieve the page from the source document.
            Page page = sourceDoc.Pages[pageToMove];

            // Add the page to the destination document.
            destDoc.Pages.Add(page);

            // Remove the original page from the source document.
            sourceDoc.Pages.Delete(pageToMove);

            // Save the modified source and destination PDFs.
            sourceDoc.Save(updatedSource);
            destDoc.Save(updatedDest);
        }

        Console.WriteLine($"Page 3 moved from '{sourcePath}' to '{destinationPath}'.");
        Console.WriteLine($"Updated files saved as '{updatedSource}' and '{updatedDest}'.");
    }
}
