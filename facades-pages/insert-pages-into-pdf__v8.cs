// Insert Pages from One PDF into Another
//
// Demonstrates how to copy pages 4‑5 from a source PDF and insert them at page 44 of a target PDF
// using Aspose.Pdf's Document and Pages.Insert APIs, then save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "merged.pdf";

        // Verify that the source and target PDFs exist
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

        // Load the PDFs using the Document class (PdfFileEditor does not expose InsertPage in recent versions)
        Document targetDoc = new Document(targetPath);
        Document sourceDoc = new Document(sourcePath);

        // Pages to insert (4‑5) – Aspose.Pdf uses 1‑based indexing.
        int startPage = 4;
        int endPage   = 5;
        // Insert at page 44 (i.e., before the existing page 44). Insert in reverse order to keep original order.
        int insertAtPage = 44;

        for (int p = endPage; p >= startPage; p--)
        {
            // Insert the page from sourceDoc into targetDoc.
            // The Insert method inserts *before* the specified page number.
            targetDoc.Pages.Insert(insertAtPage, sourceDoc.Pages[p]);
        }

        // Save the merged document.
        targetDoc.Save(outputPath);

        Console.WriteLine($"Inserted pages {startPage}-{endPage} from '{sourcePath}' into '{targetPath}' at page {insertAtPage}. Result saved as '{outputPath}'.");
    }
}
