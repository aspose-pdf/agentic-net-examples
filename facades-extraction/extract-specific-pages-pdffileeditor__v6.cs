// Extract Specific Pages from PDF
//
// Demonstrates how to extract selected pages (5, 15, 25, 35) from a source PDF using Aspose.Pdf's
// PdfFileEditor and save them to a new file.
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
        const string outputPath = "spaced_pages.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable; instantiate directly.
            PdfFileEditor editor = new PdfFileEditor();

            // Pages to extract (1‑based indexing).
            int[] pagesToExtract = new int[] { 5, 15, 25, 35 };

            // Correct argument order: source file, pages array, destination file.
            editor.Extract(sourcePath, pagesToExtract, outputPath);

            Console.WriteLine($"Pages extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
