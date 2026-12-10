// Insert PDF Pages into Target Document
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileEditor to insert pages 1‑4 from source.pdf into
// target.pdf at page 46 and save the result as combined.pdf, with basic file existence checks and
// error handling.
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
        const string outputPath = "combined.pdf";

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

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
            var editor = new PdfFileEditor();

            // Insert pages 1‑4 from source.pdf into target.pdf at page 46
            // Correct signature: Insert(string targetFile, int insertLocation,
            //                         string sourceFile, int startPage, int endPage,
            //                         string outputFile)
            editor.Insert(targetPath, 46, sourcePath, 1, 4, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
