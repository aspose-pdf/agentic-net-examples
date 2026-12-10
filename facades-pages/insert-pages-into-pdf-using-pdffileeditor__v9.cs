// Insert Pages from One PDF into Another
//
// Shows how to insert a range of pages from a source PDF into a target PDF at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor.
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
            // PdfFileEditor does not implement IDisposable, so we instantiate it directly.
            var editor = new PdfFileEditor();

            // Insert pages 5‑9 from source.pdf into target.pdf at page 25 and save as result.pdf.
            // Correct overload: Insert(string inputFile, int insertLocation, string sourceFile,
            //                         int startPage, int endPage, string outputFile)
            bool ok = editor.Insert(targetPath, 25, sourcePath, 5, 9, resultPath);

            Console.WriteLine(ok
                ? $"Pages 5‑9 from '{sourcePath}' inserted into '{resultPath}' at position 25."
                : "Insert operation failed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
