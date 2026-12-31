// Extract Specific Pages from PDF
//
// Shows how to extract selected pages (11, 22, 33) from a source PDF using
// Aspose.Pdf.Facades.PdfFileEditor and save them to a new PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "pages_set.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable; instantiate directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Pages are 1‑based. Extract pages 11, 22, and 33.
        int[] pagesToExtract = new int[] { 11, 22, 33 };

        try
        {
            // Correct overload: Extract(sourcePath, pagesArray, outputPath)
            editor.Extract(sourcePath, pagesToExtract, outputPath);
            Console.WriteLine($"Pages extracted successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Extraction failed: {ex.Message}");
        }
    }
}
