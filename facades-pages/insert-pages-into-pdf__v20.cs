// Insert Pages from One PDF into Another
//
// Shows how to insert pages 1‑3 from a source PDF into a target PDF at a specific page number using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string resultPath = "result.pdf";
        const int insertPosition = 70; // 1‑based page number where insertion occurs
        const int startPage = 1;
        const int endPage = 3;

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

        // PdfFileEditor does not implement IDisposable; instantiate directly
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 1‑3 from source.pdf into target.pdf at page 70,
        // saving the combined document as result.pdf.
        // Overload: Insert(string inputFile, int insertLocation,
        //                  string portFile, int startPage, int endPage,
        //                  string outputFile)
        editor.Insert(targetPath, insertPosition, sourcePath, startPage, endPage, resultPath);

        Console.WriteLine($"Inserted pages {startPage}-{endPage} from '{sourcePath}' into '{targetPath}' at page {insertPosition}. Result saved as '{resultPath}'.");
    }
}