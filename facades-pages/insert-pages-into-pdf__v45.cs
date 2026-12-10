// Insert Pages from One PDF into Another
//
// Shows how to insert pages 1‑4 from a source PDF into a target PDF at page 26 using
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
        const string outputPath = "combined.pdf";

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

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 1‑4 from source.pdf into target.pdf at page 26
            // Overload: Insert(string inputFile, int insertLocation,
            //                  string portFile, int startPage, int endPage,
            //                  string outputFile)
            editor.Insert(targetPath, 26, sourcePath, 1, 4, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}