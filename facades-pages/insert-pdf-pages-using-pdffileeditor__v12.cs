// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a specified position and save the result.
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
        const string outputPath   = "updated.pdf";
        const int    insertAtPage = 83;   // insert after page 83
        const int    startPage    = 2;    // first page to take from source
        const int    endPage      = 5;    // last page to take from source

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
            // PdfFileEditor does NOT implement IDisposable, so no using block
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 2‑5 from source.pdf into target.pdf at page 83,
            // and save the result as updated.pdf.
            // Overload: Insert(string inputFile, int insertLocation,
            //                  string portFile, int startPage, int endPage,
            //                  string outputFile)
            editor.Insert(targetPath, insertAtPage, sourcePath, startPage, endPage, outputPath);

            Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}. Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}