// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 4‑7 from a source PDF into a target PDF at page 9 using
// Aspose.Pdf.Facades.PdfFileEditor and save the combined document.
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

        // Verify that both input files exist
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

        // Create the PdfFileEditor (it does NOT implement IDisposable, so no using block)
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 4‑7 from source.pdf into target.pdf at page 9,
        // and save the combined document as result.pdf.
        // Insert overload: Insert(string inputFile, int insertLocation,
        //                         string portFile, int startPage, int endPage,
        //                         string outputFile)
        editor.Insert(targetPath, 9, sourcePath, 4, 7, resultPath);

        Console.WriteLine($"Pages 4‑7 from '{sourcePath}' inserted into '{targetPath}' at page 9.");
        Console.WriteLine($"Result saved to '{resultPath}'.");
    }
}