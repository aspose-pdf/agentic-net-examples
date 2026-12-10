// Insert PDF Pages at a Specific Position
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 3‑6 from a source PDF
// into a target PDF at page 99 and save the result.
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

        // Verify that both input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"File not found: {targetPath}");
            return;
        }

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"File not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 3‑6 from source.pdf into target.pdf after page 99
            // Overload: Insert(string inputFile, int insertLocation, string portFile,
            //                  int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 99, sourcePath, 3, 6, outputPath);

            Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF insertion: {ex.Message}");
        }
    }
}