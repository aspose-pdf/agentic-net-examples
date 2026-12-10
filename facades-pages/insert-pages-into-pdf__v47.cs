// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 5‑8 from a source PDF into a
// target PDF at page 30 and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string resultPath = "result.pdf";

        // Verify input files exist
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

        // Ensure the result file does not already exist (optional cleanup)
        if (File.Exists(resultPath))
            File.Delete(resultPath);

        // PdfFileEditor does not implement IDisposable, so no using block is required
        var editor = new PdfFileEditor();

        // Pages to insert from the source document (1‑based page numbers)
        int[] pagesToInsert = { 5, 6, 7, 8 };

        // Insert the selected pages from source.pdf into target.pdf at page 30
        // Signature: Insert(string targetFile, int insertLocation, string sourceFile, int[] pageNumbers, string outputFile)
        bool ok = editor.Insert(targetPath, 30, sourcePath, pagesToInsert, resultPath);

        Console.WriteLine(ok
            ? $"Inserted pages 5‑8 from '{sourcePath}' into '{targetPath}' at page 30. Result saved as '{resultPath}'."
            : "Insert operation failed.");
    }
}
