// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 2‑3 from a source PDF
// into a target PDF at a specific position and save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // pages 2‑3 will be taken from this file
        const string targetPath = "target.pdf";   // pages will be inserted into this file
        const string outputPath = "combined.pdf"; // result file

        // Verify that input files exist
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
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap it in a using block
            var editor = new PdfFileEditor();

            // Insert pages 2‑3 from source.pdf into target.pdf at position 11
            // Signature: Insert(string inputFile, int insertLocation, string portFile,
            //                  int startPage, int endPage, string outputFile)
            bool ok = editor.Insert(targetPath, 11, sourcePath, 2, 3, outputPath);

            if (ok)
            {
                Console.WriteLine($"Pages 2‑3 from '{sourcePath}' inserted into '{targetPath}' at page 11.");
                Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Page insertion reported failure.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
