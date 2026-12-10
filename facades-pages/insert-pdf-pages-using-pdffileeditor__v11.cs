// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 4‑9 from a source PDF into a target PDF at a specific location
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
        // Input files
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string sourcePath = "source.pdf";   // PDF providing pages 4‑9
        const string outputPath = "combined.pdf"; // Resulting PDF

        // Verify that the source files exist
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
            // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 4‑9 from source.pdf into target.pdf at page 81
            // Overload: Insert(string inputFile, int insertLocation, string portFile,
            //                  int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 81, sourcePath, 4, 9, outputPath);

            Console.WriteLine($"Pages 4‑9 from '{sourcePath}' inserted into '{targetPath}' at page 81.");
            Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}