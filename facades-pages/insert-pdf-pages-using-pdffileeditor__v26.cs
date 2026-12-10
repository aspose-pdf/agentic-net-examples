// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 4‑9 from a source PDF into a target PDF at a specific page
// number and save the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "merged.pdf";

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

        // PdfFileEditor does not implement IDisposable, so no using block is needed
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 4‑9 from source.pdf into target.pdf at page 29
        // Overload: Insert(string inputFile, int insertLocation, string portFile, int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 29, sourcePath, 4, 9, outputPath);

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}