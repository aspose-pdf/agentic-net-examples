// Extract Specific Pages from PDF using PdfFileEditor
//
// Shows how to extract pages 2, 4, and 6 from an existing PDF and save them as a new document with
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "document.pdf";
        const string outputPath = "specific_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate normally.
            PdfFileEditor editor = new PdfFileEditor();

            // Pages to extract (1‑based indexing).
            int[] pagesToExtract = new int[] { 2, 4, 6 };

            // Correct overload: Extract(sourcePath, pagesArray, destinationPath)
            editor.Extract(inputPath, pagesToExtract, outputPath);

            Console.WriteLine($"Extracted pages saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
