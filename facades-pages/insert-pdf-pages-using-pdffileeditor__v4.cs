// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert a range of pages from one PDF into another PDF at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

        const int startPage = 5;          // first page to take from source.pdf
        const int endPage   = 9;          // last page to take from source.pdf
        const int insertLocation = 40;    // page number in target.pdf where insertion occurs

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
            // PdfFileEditor resides in Aspose.Pdf.Facades; it does NOT implement IDisposable
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 5‑9 from source.pdf into target.pdf at page 40,
            // and write the combined document to result.pdf
            editor.Insert(targetPath, insertLocation, sourcePath, startPage, endPage, resultPath);

            Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at page {insertLocation}.");
            Console.WriteLine($"Result saved as '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}