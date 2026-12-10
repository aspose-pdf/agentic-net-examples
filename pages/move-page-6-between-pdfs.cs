// Move Page 6 from Source PDF to Destination PDF
//
// Shows how to extract page 6 from one PDF, append it to another PDF, and save both modified
// documents using Aspose.Pdf.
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
        const string sourceOutPath = "source_modified.pdf";
        const string destOutPath   = "destination_modified.pdf";

        if (!File.Exists(sourcePath) || !File.Exists(destPath))
        {
            Console.Error.WriteLine("Source or destination file not found.");
            return;
        }

        // Load both PDFs inside using blocks for deterministic disposal
        using (Document sourceDoc = new Document(sourcePath))
        using (Document destDoc = new Document(destPath))
        {
            // Verify that the source PDF has at least 6 pages (1‑based indexing)
            if (sourceDoc.Pages.Count < 6)
            {
                Console.Error.WriteLine("Source PDF does not contain page 6.");
                return;
            }

            // Extract page 6 from the source document
            Page page6 = sourceDoc.Pages[6]; // Aspose.Pdf uses 1‑based page indexing

            // Append the extracted page to the destination document
            destDoc.Pages.Add(page6);

            // Remove page 6 from the source document
            sourceDoc.Pages.Delete(6);

            // Save the modified documents
            sourceDoc.Save(sourceOutPath);
            destDoc.Save(destOutPath);
        }

        Console.WriteLine("Page 6 moved successfully.");
    }
}