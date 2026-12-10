// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 5‑8 from a source PDF into a target PDF at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor and save the merged document.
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
        const string outputPath = "merged.pdf";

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
            // PdfFileEditor does not implement IDisposable; do not use a using block
            var editor = new PdfFileEditor();

            // Insert pages 5‑8 from source.pdf into target.pdf at page 49
            // Correct overload: Insert(targetFile, insertLocation, sourceFile, startPage, endPage, outputFile)
            editor.Insert(targetPath, 49, sourcePath, 5, 8, outputPath);

            Console.WriteLine($"Inserted pages 5‑8 from '{sourcePath}' into '{targetPath}' at page 49. Saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
