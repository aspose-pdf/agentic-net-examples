// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 7‑10 from a source PDF into a target PDF at page 17 using
// Aspose.Pdf.Facades.PdfFileEditor and save the result as a new file.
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
        const string outputPath = "final.pdf";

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

        try
        {
            // PdfFileEditor does not implement IDisposable, so we instantiate it directly
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 7‑10 from source.pdf into target.pdf at page 17
            // Overload: Insert(string inputFile, int insertLocation, string portFile, int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 17, sourcePath, 7, 10, outputPath);

            Console.WriteLine($"Inserted pages 7‑10 from '{sourcePath}' into '{targetPath}' at page 17. Saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}