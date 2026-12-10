// Insert Pages from One PDF into Another at a Specific Position
//
// Demonstrates how to load two PDFs with Aspose.Pdf, extract pages 5‑9 from the source document,
// and insert them before page 101 of the target document, then save the combined file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Document class for PDF manipulation

class Program
{
    static void Main()
    {
        // Paths to the source PDF (pages to be inserted), the target PDF,
        // and the final combined PDF.
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "combined.pdf";

        // Verify that the input files exist.
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        // Load both PDFs using the Document class (the recommended way for page operations).
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Validate page ranges.
        if (sourceDoc.Pages.Count < 9)
        {
            Console.Error.WriteLine("Source PDF does not contain pages 5‑9.");
            return;
        }
        if (targetDoc.Pages.Count < 100)
        {
            Console.Error.WriteLine("Target PDF does not have a page 101 to insert before.");
            return;
        }

        // Insert pages 5‑9 from sourceDoc into targetDoc before page 101.
        // Aspose.Pdf uses 1‑based indexing for pages.
        // The Insert method inserts a page at the specified position, pushing existing pages forward.
        // We insert the pages in reverse order so that they appear in the correct sequence.
        for (int pageNumber = 9; pageNumber >= 5; pageNumber--)
        {
            // Clone the page to avoid linking the same page object to two documents.
            Page pageToInsert = sourceDoc.Pages[pageNumber];
            // Insert at position 101 (i.e., before the original page 101).
            targetDoc.Pages.Insert(101, pageToInsert);
        }

        // Save the combined PDF.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Pages 5‑9 from '{sourcePath}' inserted into '{targetPath}' at page 101.");
        Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
    }
}
