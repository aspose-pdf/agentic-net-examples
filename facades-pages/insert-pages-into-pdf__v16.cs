// Insert Pages from One PDF into Another
//
// Shows how to extract pages 1‑3 from a source PDF and insert them at page 55 of a target PDF using
// Aspose.Pdf.Facades.PdfFileEditor, then save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

        // Pages to extract from source (1‑based indexing)
        const int startPage = 1;
        const int endPage   = 3;

        // Position in target where pages will be inserted (1‑based)
        const int insertAtPage = 55;

        // Verify that input files exist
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
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Build the page array for the range startPage‑endPage (inclusive)
            int pageCount = endPage - startPage + 1;
            int[] pages = new int[pageCount];
            for (int i = 0; i < pageCount; i++)
                pages[i] = startPage + i;

            // Correct overload order for Insert in Aspose.Pdf.Facades.PdfFileEditor:
            // Insert(string sourceFile, int insertAtPage, string targetFile, int[] sourcePages, string outputFile)
            editor.Insert(sourcePath, insertAtPage, targetPath, pages, resultPath);

            Console.WriteLine($"Inserted pages {startPage}-{endPage} from '{sourcePath}' into '{targetPath}' at page {insertAtPage}. Result saved as '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
