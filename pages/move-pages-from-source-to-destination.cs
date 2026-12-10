// Move Pages from Source PDF to Destination PDF
//
// Shows how to copy the first three pages of a PDF to another PDF, delete those pages from the
// original, and save both updated documents using Aspose.Pdf.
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

        // Verify input files exist
        if (!File.Exists(sourcePath) || !File.Exists(destinationPath))
        {
            Console.Error.WriteLine("Source or destination PDF not found.");
            return;
        }

        // Load both PDFs; using ensures deterministic disposal
        using (Document source = new Document(sourcePath))
        using (Document destination = new Document(destinationPath))
        {
            // Number of pages to move (1‑based indexing)
            const int pagesToMove = 3;

            // Move pages one by one: always take the first page of the source (index 1)
            // because after each deletion the next page shifts to index 1.
            for (int i = 0; i < pagesToMove; i++)
            {
                // Get the page to move
                Page page = source.Pages[1];

                // Append the page to the destination document
                destination.Pages.Add(page);

                // Remove the page from the source document
                source.Pages.Delete(1);
            }

            // Save the updated documents
            source.Save(sourceOutput);
            destination.Save(destinationOutput);
        }

        Console.WriteLine("Pages 1‑3 moved from source to destination and both PDFs saved.");
    }
}
