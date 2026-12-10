// Insert PDF Pages at Specific Position
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a given page number and save the merged document.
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
        const int insertPosition  = 109; // page number after which the pages will be inserted
        const int startPage       = 3;   // first page to take from source
        const int endPage         = 6;   // last page to take from source

        // Verify that the input files exist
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
            // PdfFileEditor does NOT implement IDisposable, so do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 3‑6 from source.pdf into target.pdf at page 109
            // Overload: Insert(string inputFile, int insertLocation, string portFile,
            //                  int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, insertPosition, sourcePath, startPage, endPage, outputPath);

            Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at page {insertPosition}.");
            Console.WriteLine($"Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}