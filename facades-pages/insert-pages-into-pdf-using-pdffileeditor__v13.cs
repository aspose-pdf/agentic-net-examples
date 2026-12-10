// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 3‑8 from a source PDF into a target PDF at a specific position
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

        // Verify that the input files exist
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
            // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block
            var editor = new PdfFileEditor();

            // Insert pages 3‑8 from source.pdf into target.pdf at page 30
            // Correct overload signature:
            // Insert(string targetFile, int insertAtPage, string sourceFile, int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 30, sourcePath, 3, 8, resultPath);

            Console.WriteLine($"Pages inserted successfully. Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
