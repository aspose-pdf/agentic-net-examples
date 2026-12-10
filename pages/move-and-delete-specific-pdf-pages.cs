// Move and Delete Specific PDF Pages
//
// Demonstrates how to extract selected pages from a PDF, add them to a new document, delete the
// original pages, and save both the modified source and the extracted document using Aspose.Pdf.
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
        const string targetPath = "extracted_pages.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Use nested using blocks for deterministic disposal
        using (Document source = new Document(sourcePath))
        using (Document target = new Document())
        {
            // Pages to move (process in descending order to keep indices valid after deletions)
            int[] pagesToMove = { 6, 4, 2 };
            foreach (int pageNum in pagesToMove)
            {
                // Get the page reference from the source document
                Page page = source.Pages[pageNum];
                // Add a copy of the page to the target document
                target.Pages.Add(page);
                // Remove the original page from the source document
                source.Pages.Delete(pageNum);
            }

            // Save the modified source document (pages 2,4,6 removed)
            source.Save("source_modified.pdf");

            // Save the document containing the moved pages
            target.Save(targetPath);
        }

        Console.WriteLine("Pages moved and source document saved.");
    }
}
