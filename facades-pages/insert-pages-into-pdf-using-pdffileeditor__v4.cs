// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 2‑4 from a source PDF into a
// target PDF at page 72 and save the result.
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
        const string outputPath = "final.pdf";

        // Verify that the input files exist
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
            // PdfFileEditor does NOT implement IDisposable, so do NOT wrap it in a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 2‑4 from source.pdf into target.pdf at page 72
            // Correct overload: Insert(sourceFile, startPage, targetFile, endPage, insertAtPage, outputFile)
            editor.Insert(sourcePath, 2, targetPath, 4, 72, outputPath);

            Console.WriteLine($"Pages 2‑4 from '{sourcePath}' inserted into '{targetPath}' at page 72.");
            Console.WriteLine($"Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
