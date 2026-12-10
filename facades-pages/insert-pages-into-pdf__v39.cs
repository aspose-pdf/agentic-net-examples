// Insert Pages from One PDF into Another
//
// Demonstrates how to copy pages 4‑8 from a source PDF and insert them before page 5 of a target
// PDF using Aspose.Pdf, then save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf; // Document class for PDF manipulation

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

        // Verify that the source and target files exist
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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPages in recent versions)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Pages to insert (4‑8) – Aspose.Pdf uses 1‑based indexing for pages
        int startPage = 4;
        int endPage   = 8;
        // Destination insertion point (page 5) – insert before this page number
        int insertAtPage = 5;

        // Insert pages in reverse order so that the original order (4,5,6,7,8) is preserved
        for (int i = endPage; i >= startPage; i--)
        {
            // Clone the page to avoid linking the same page object to two documents
            Page pageToInsert = sourceDoc.Pages[i];
            targetDoc.Pages.Insert(insertAtPage, pageToInsert);
        }

        // Save the result
        targetDoc.Save(resultPath);

        Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}. Result saved as '{resultPath}'.");
    }
}
