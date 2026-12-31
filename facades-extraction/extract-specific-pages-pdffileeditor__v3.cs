// Extract Specific Pages from PDF using PdfFileEditor
//
// Demonstrates how to extract selected pages (9, 18, 27, 36) from an existing PDF and save them as
// a new document using Aspose.Pdf's PdfFileEditor.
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
        const string outputPath = "multi_array.pdf";
        int[] pagesToExtract = new int[] { 9, 18, 27, 36 };

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable; do NOT use a using block.
        PdfFileEditor editor = new PdfFileEditor();

        try
        {
            // Extract the specified pages and save them to a new PDF.
            editor.Extract(sourcePath, pagesToExtract, outputPath);
            Console.WriteLine($"Pages extracted successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Extraction failed: {ex.Message}");
        }
    }
}