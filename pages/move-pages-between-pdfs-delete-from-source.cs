// Move Pages Between PDFs and Delete from Source
//
// Loads two PDF files, copies pages 4‑6 from the source PDF to the destination PDF, removes those
// pages from the source, and saves the updated documents.
//
// Aspose.PDF for .NET 26.11.0 example (Pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath      = "source.pdf";
        const string destinationPath = "destination.pdf";
        const string sourceOutPath   = "source_updated.pdf";
        const string destOutPath     = "destination_updated.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destinationPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both documents inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc   = new Document(destinationPath))
        {
            // Copy pages 4,5,6 from source to destination
            // Pages are 1‑based, so we access indices 4,5,6 directly
            destDoc.Pages.Add(sourceDoc.Pages[4]);
            destDoc.Pages.Add(sourceDoc.Pages[5]);
            destDoc.Pages.Add(sourceDoc.Pages[6]);

            // Delete the moved pages from the source document.
            // Delete in reverse order to keep the original indices valid.
            sourceDoc.Pages.Delete(6);
            sourceDoc.Pages.Delete(5);
            sourceDoc.Pages.Delete(4);

            // Save the modified documents
            sourceDoc.Save(sourceOutPath);
            destDoc.Save(destOutPath);
        }

        Console.WriteLine($"Pages moved. Updated files saved as '{sourceOutPath}' and '{destOutPath}'.");
    }
}