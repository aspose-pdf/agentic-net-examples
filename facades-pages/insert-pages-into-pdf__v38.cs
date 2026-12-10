// Insert Pages from One PDF into Another
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a specific position and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        const string targetPath   = "target.pdf";
        const string sourcePath   = "source.pdf";
        const string outputPath   = "updated.pdf";

        // Verify that input files exist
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

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 2‑5 from source.pdf into target.pdf at page 3
            // Overload: Insert(string inputFile, int insertLocation, string portFile,
            //                  int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 3, sourcePath, 2, 5, outputPath);

            Console.WriteLine($"Pages inserted successfully. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}