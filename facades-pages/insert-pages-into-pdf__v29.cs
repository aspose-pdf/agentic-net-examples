// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 4‑9 from a source PDF into a
// target PDF at page 105 and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string sourcePath = "source.pdf";   // PDF providing pages 4‑9
        const string resultPath = "result.pdf";   // Output PDF

        // Verify that input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // Create the editor (PdfFileEditor does NOT implement IDisposable, so no using block)
            PdfFileEditor editor = new PdfFileEditor();

            // Pages to insert from the source PDF (4 through 9 inclusive)
            int[] pagesToInsert = new int[] { 4, 5, 6, 7, 8, 9 };

            // Insert after page 105 of the target PDF
            // If the target PDF has fewer than 105 pages, Aspose.Pdf will append at the end.
            editor.Insert(targetPath, 105, sourcePath, pagesToInsert, resultPath);

            Console.WriteLine($"Pages {string.Join(",", pagesToInsert)} from '{sourcePath}' inserted after page 105 of '{targetPath}'.");
            Console.WriteLine($"Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}