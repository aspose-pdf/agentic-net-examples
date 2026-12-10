// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 1‑3 from a source PDF into a target PDF at a specific location
// using Aspose.Pdf.Facades.PdfFileEditor and save the combined document.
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

            // Insert pages 1‑3 from source.pdf into target.pdf at page 11 and save as combined.pdf
            // Overload signature: Insert(string inputFile, int insertLocation, string portFile,
            //                           int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 11, sourcePath, 1, 3, outputPath);

            Console.WriteLine($"Pages 1‑3 from '{sourcePath}' inserted into '{targetPath}' at page 11 and saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
