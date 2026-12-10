// Insert Pages from One PDF into Another Using PdfFileEditor
//
// Demonstrates how to insert pages 4‑7 from a source PDF into a target PDF at a specific position
// using Aspose.Pdf's PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf;
using Aspose.Pdf.Facades; // PdfFileEditor lives here

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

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

        try
        {
            // Load the source document only to validate the page range
            Document sourceDoc = new Document(sourcePath);

            // Define the page range to copy and the insertion point
            int startPage = 4; // inclusive, 1‑based
            int endPage   = 7; // inclusive
            int insertAtPage = 120; // 1‑based position in the target document where the new pages should appear

            // Validate the requested page range
            if (startPage < 1 || endPage > sourceDoc.Pages.Count || startPage > endPage)
            {
                Console.Error.WriteLine("Invalid source page range.");
                return;
            }

            // Build the array of source page numbers to insert
            int[] pagesToInsert = Enumerable.Range(startPage, endPage - startPage + 1).ToArray();

            // PdfFileEditor.Insert inserts *after* the page number supplied.
            // To make the new pages start at "insertAtPage", we insert after (insertAtPage - 1).
            int insertAfterPage = Math.Max(insertAtPage - 1, 0); // 0 means insert at the very beginning

            PdfFileEditor editor = new PdfFileEditor();
            // The Insert overload does not support named arguments; use positional parameters.
            // Signature: Insert(string basePdfPath, int insertAtPage, string sourcePdfPath, int[] sourcePages, string outputPdfPath)
            editor.Insert(targetPath, insertAfterPage, sourcePath, pagesToInsert, resultPath);

            Console.WriteLine($"Pages {startPage}-{endPage} inserted into '{targetPath}' at position {insertAtPage}. Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
