// Insert PDF Pages into Another Document
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 6‑8 from a source PDF
// into a target PDF at a specific location and save the result.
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
        const string outputPath = "merged.pdf";

        // Verify that the source and target files exist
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

        // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 6‑8 from source.pdf into target.pdf at page 24
        // Overload: Insert(string inputFile, int insertLocation, string portFile, int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 24, sourcePath, 6, 8, outputPath);

        Console.WriteLine($"Inserted pages 6‑8 from '{sourcePath}' into '{targetPath}' at page 24. Saved as '{outputPath}'.");
    }
}