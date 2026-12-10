// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from one PDF
// file into another at a specified position and save the result.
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
        const string resultPath   = "result.pdf";
        const int  insertAtPage   = 90;   // page number in target where insertion starts (1‑based)
        const int  startPageSrc   = 5;    // first page to take from source
        const int  endPageSrc     = 9;    // last page to take from source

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

        // PdfFileEditor does NOT implement IDisposable, so no using block is required
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 5‑9 from source.pdf into target.pdf at page 90,
        // and save the combined document as result.pdf.
        // Overload signature:
        // Insert(string inputFile, int insertLocation, string portFile,
        //        int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, insertAtPage, sourcePath, startPageSrc, endPageSrc, resultPath);

        Console.WriteLine($"Pages {startPageSrc}-{endPageSrc} from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}.");
        Console.WriteLine($"Result saved as '{resultPath}'.");
    }
}