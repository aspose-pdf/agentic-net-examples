// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 1‑3 from a source PDF into a target PDF at a specific position
// and save the result as a new file using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "combined.pdf";

        // Verify input files exist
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

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block
            var editor = new PdfFileEditor();

            // Insert pages 1‑3 from source.pdf into target.pdf at page 21, save as combined.pdf
            // Signature: Insert(string inputFile, int insertLocation, string portFile, int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 21, sourcePath, 1, 3, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
