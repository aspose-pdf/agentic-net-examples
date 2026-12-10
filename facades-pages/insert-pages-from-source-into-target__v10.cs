// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf's PdfFileEditor to insert pages 6‑9 from a source PDF into a
// target PDF at a specific position and save the result.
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

        // Create the PdfFileEditor (it does NOT implement IDisposable)
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 6‑9 from source.pdf into target.pdf at page 14
        // Overload: Insert(string inputFile, int insertLocation,
        //                  string portFile, int startPage, int endPage,
        //                  string outputFile)
        editor.Insert(targetPath, 14, sourcePath, 6, 9, outputPath);

        Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
    }
}