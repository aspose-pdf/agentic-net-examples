// Move PDF Page to New Document and Delete from Source
//
// Demonstrates how to extract a specific page from a PDF, save it as a separate document, and
// remove that page from the original PDF using Aspose.Pdf.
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
        const string movedPath = "moved_page.pdf";
        const string updatedSourcePath = "source_updated.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source PDF and create an empty target PDF
        using (Document source = new Document(sourcePath))
        using (Document target = new Document())
        {
            // Pages collection is 1‑based. Retrieve page 3 from the source document.
            Page pageToMove = source.Pages[3];

            // Add the retrieved page to the target document. The Add method copies the page.
            target.Pages.Add(pageToMove);

            // Delete the original page from the source document.
            source.Pages.Delete(3);

            // Save the new PDF that contains the moved page.
            target.Save(movedPath);

            // Save the source PDF after the page has been removed.
            source.Save(updatedSourcePath);
        }

        Console.WriteLine($"Page 3 moved to '{movedPath}' and source PDF saved as '{updatedSourcePath}'.");
    }
}
