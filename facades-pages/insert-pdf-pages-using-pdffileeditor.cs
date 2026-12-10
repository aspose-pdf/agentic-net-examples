// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 1‑3 from a source PDF into a target PDF at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor and save the merged document.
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
        const string outputPath = "merged.pdf";

        // Verify input files exist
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

        // PdfFileEditor does NOT implement IDisposable, so instantiate directly
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 1‑3 from source.pdf into target.pdf at page 4
        // Overload: Insert(string inputFile, int insertLocation, string portFile,
        //                  int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 4, sourcePath, 1, 3, outputPath);

        Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
    }
}