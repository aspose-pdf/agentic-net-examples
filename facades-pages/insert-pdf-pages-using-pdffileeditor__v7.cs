// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 4‑8 from a source PDF
// into a target PDF at page 61 and save the combined document.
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
        const string outputPath = "combined.pdf";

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

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 4‑8 from source.pdf into target.pdf at page 61
        // Overload: Insert(string inputFile, int insertLocation,
        //                  string portFile, int startPage, int endPage,
        //                  string outputFile)
        editor.Insert(targetPath, 61, sourcePath, 4, 8, outputPath);

        Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
    }
}