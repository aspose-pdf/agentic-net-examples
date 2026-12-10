// Move Pages Between PDFs with Aspose.Pdf
//
// Demonstrates how to copy pages 8‑10 from a source PDF to a destination PDF, delete those pages
// from the source, and save both modified documents using Aspose.Pdf.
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

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Use deterministic disposal for both documents.
        using (Document source = new Document(sourcePath))
        using (Document destination = new Document(destPath))
        {
            // Pages are 1‑based. Copy pages 8, 9 and 10 from source to destination.
            for (int pageNumber = 8; pageNumber <= 10; pageNumber++)
            {
                // Adding a page from one Document to another creates a copy of the page.
                destination.Pages.Add(source.Pages[pageNumber]);
            }

            // Remove the moved pages from the source document.
            // Delete in descending order to keep the remaining indices stable.
            for (int pageNumber = 10; pageNumber >= 8; pageNumber--)
            {
                source.Pages.Delete(pageNumber);
            }

            // Save the modified documents.
            source.Save(sourceOut);
            destination.Save(destOut);
        }

        Console.WriteLine($"Pages moved. Saved '{sourceOut}' and '{destOut}'.");
    }
}
