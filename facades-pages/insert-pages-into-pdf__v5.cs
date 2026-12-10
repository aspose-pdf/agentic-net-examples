// Insert Pages from One PDF into Another
//
// Demonstrates extracting pages 2‑4 from a source PDF and inserting them after page 5 of a target
// PDF using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages to insert (2‑4)
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string resultPath = "result.pdf";   // Final output PDF

        // Validate input files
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
            // Pages to extract from the source PDF (2, 3, 4)
            int startPage = 2;
            int endPage   = 4;

            // Page number in the target PDF after which the new pages will be inserted.
            // Aspose.Pdf.Facades uses 1‑based indexing.
            int insertAfterPage = 5;

            // PdfFileEditor does NOT implement IDisposable – do NOT wrap in a using block.
            var editor = new PdfFileEditor();

            // Insert the selected page range from source.pdf into target.pdf at the specified position.
            // Signature: Insert(string inputFile, int insertLocation, string portFile, int startPage, int endPage, string outputFile)
            bool success = editor.Insert(targetPath, insertAfterPage, sourcePath, startPage, endPage, resultPath);

            Console.WriteLine(success
                ? $"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' after page {insertAfterPage}. Result saved as '{resultPath}'."
                : $"Insertion failed for some reason. Check the Aspose.Pdf logs for details.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
