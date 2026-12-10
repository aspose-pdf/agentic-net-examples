// Insert PDF Pages into Another Document
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a specific position and save the merged result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath   = "target.pdf";
        const string sourcePath   = "source.pdf";
        const string outputPath   = "merged.pdf";
        const int insertPosition  = 69;   // page number in target where insertion occurs (1‑based)
        const int startPage       = 4;    // first page to take from source (1‑based)
        const int endPage         = 9;    // last page to take from source (inclusive)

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
            // PdfFileEditor does NOT implement IDisposable, so no using block is needed
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 4‑9 from source.pdf into target.pdf at page 69,
            // and save the result as merged.pdf.
            // Overload: Insert(string inputFile, int insertLocation,
            //                  string portFile, int startPage, int endPage,
            //                  string outputFile)
            editor.Insert(targetPath, insertPosition, sourcePath, startPage, endPage, outputPath);

            Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at page {insertPosition}.");
            Console.WriteLine($"Merged file saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}