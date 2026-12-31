// Extract Specific Pages from PDF
//
// Demonstrates how to extract selected pages (1, 5, 9, 13) from an existing PDF file and save them
// as a new PDF using Aspose.Pdf's PdfFileEditor.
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
        const string outputPath = "custom_pages.pdf";

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – instantiate normally
            PdfFileEditor editor = new PdfFileEditor();

            // Pages are 1‑based; specify the pages to extract
            int[] pagesToExtract = new int[] { 1, 5, 9, 13 };

            // Correct argument order: source file, pages array, output file
            editor.Extract(sourcePath, pagesToExtract, outputPath);

            Console.WriteLine($"Pages extracted successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
