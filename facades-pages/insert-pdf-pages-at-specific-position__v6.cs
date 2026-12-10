// Insert PDF Pages at a Specific Position
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 4‑7 from a source PDF
// into a target PDF at page 100 and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string sourcePath = "source.pdf";   // PDF providing pages 4‑7
        const string resultPath = "result.pdf";   // Output file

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
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 4‑7 from source.pdf into target.pdf at page 100
            // Signature: Insert(string inputFile, int insertLocation, string sourceFile,
            //                   int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 100, sourcePath, 4, 7, resultPath);

            Console.WriteLine($"Pages 4‑7 from '{sourcePath}' inserted into '{targetPath}' at page 100.");
            Console.WriteLine($"Result saved as '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}