// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 1‑4 from a source PDF into a target PDF at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor and save the result as a new file.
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

        // Verify that the input files exist before proceeding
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
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block
            var editor = new PdfFileEditor();

            // Insert pages 1‑4 from source.pdf into target.pdf at page 15 and save as result.pdf.
            // Correct overload signature (Aspose.PDF 26.x):
            //   Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 15, sourcePath, 1, 4, resultPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
