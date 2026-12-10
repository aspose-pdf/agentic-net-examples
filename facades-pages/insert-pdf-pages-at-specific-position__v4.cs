// Insert PDF Pages at a Specific Position
//
// Demonstrates how to insert pages 3‑5 from one PDF into another PDF at page 88 using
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
        const string outputPath = "updated.pdf";
        const int insertLocation = 88; // 1‑based page number where insertion starts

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

        // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 3‑5 from source.pdf into target.pdf at page 88,
        // then save the result as updated.pdf.
        // Overload: Insert(string inputFile, int insertLocation,
        //                  string portFile, int startPage, int endPage,
        //                  string outputFile)
        editor.Insert(targetPath, insertLocation, sourcePath, 3, 5, outputPath);

        Console.WriteLine($"Pages inserted successfully. Result saved to '{outputPath}'.");
    }
}