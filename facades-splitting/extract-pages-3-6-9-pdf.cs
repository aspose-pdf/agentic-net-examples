// Extract Pages 3, 6, and 9 from a PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract specific pages (3, 6, and 9)
// from an existing PDF and save them as a new document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "extracted_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate it directly.
            PdfFileEditor editor = new PdfFileEditor();

            // Pages are 1‑based. Extract pages 3, 6, and 9.
            int[] pagesToExtract = new[] { 3, 6, 9 };

            // Argument order: source file, pages array, destination file.
            editor.Extract(inputPath, pagesToExtract, outputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }

        Console.WriteLine($"Pages 3, 6, 9 extracted to '{outputPath}'.");
    }
}
