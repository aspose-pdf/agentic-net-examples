// Insert Pages from One PDF into Another at a Specific Position
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 1‑4 from a source PDF
// into a target PDF at page 85 and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath   = "target.pdf";   // file to receive pages
        const string sourcePath   = "source.pdf";   // file providing pages 1‑4
        const string resultPath   = "result.pdf";   // output file
        const int insertPosition  = 85;             // insert after page 84 (1‑based)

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
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 1‑4 from source.pdf into target.pdf at page 85,
            // saving the combined document as result.pdf.
            // Overload: Insert(string inputFile, int insertLocation,
            //                 string portFile, int startPage, int endPage,
            //                 string outputFile)
            editor.Insert(targetPath, insertPosition, sourcePath, 1, 4, resultPath);

            Console.WriteLine($"Pages inserted successfully. Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}