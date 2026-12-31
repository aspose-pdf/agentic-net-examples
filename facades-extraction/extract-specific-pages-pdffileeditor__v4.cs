// Extract Specific Pages from PDF
//
// Demonstrates how to extract selected pages (1, 11, 21, 31) from a PDF using Aspose.Pdf's
// PdfFileEditor and save them as a new document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "quarterly_pages.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Pages to extract (1‑based indexing as required by Aspose.Pdf)
            int[] pagesToExtract = new int[] { 1, 11, 21, 31 };

            // Extract the specified pages and save to the output file
            editor.Extract(inputPath, pagesToExtract, outputPath);

            Console.WriteLine($"Extracted pages saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}