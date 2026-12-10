// Move and Delete Specific Pages from a PDF
//
// Shows how to extract pages 8‑10 from a source PDF into a new document and remove those pages from
// the original using Aspose.Pdf.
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
        const string movedPath  = "moved_pages.pdf";
        const string outputPath = "source_modified.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Load the source document.
        using (Document source = new Document(sourcePath))
        // Create an empty document that will hold the moved pages.
        using (Document target = new Document())
        {
            // Aspose.Pdf uses 1‑based indexing for pages.
            // To move pages 8, 9 and 10 we repeatedly add the page that is currently at index 8.
            // Adding a Page object to another Document removes it from the original document,
            // so after three iterations pages 8‑10 are no longer present in the source.
            const int startPage = 8;   // 1‑based index of the first page to move
            const int count = 3;       // number of pages to move

            for (int i = 0; i < count; i++)
            {
                // The page at position 'startPage' is moved to the target document.
                target.Pages.Add(source.Pages[startPage]);
            }

            // Save the document that now contains the moved pages.
            target.Save(movedPath);

            // Save the source document after the pages have been removed.
            source.Save(outputPath);
        }

        Console.WriteLine($"Pages 8‑10 moved to '{movedPath}' and source saved as '{outputPath}'.");
    }
}
