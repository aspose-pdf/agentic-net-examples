// Insert PDF Pages at a Specific Position
//
// Demonstrates how to insert pages 1‑3 from a source PDF into a target PDF at page 45 using
// Aspose.Pdf.Facades.PdfFileEditor and save the result.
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

        // PdfFileEditor does NOT implement IDisposable, so we do NOT use a using block
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 1‑3 from source.pdf into target.pdf at page 45
        // Overload: Insert(string inputFile, int insertLocation, string portFile,
        //                  int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 45, sourcePath, 1, 3, resultPath);

        Console.WriteLine($"Pages inserted successfully. Result saved to '{resultPath}'.");
    }
}