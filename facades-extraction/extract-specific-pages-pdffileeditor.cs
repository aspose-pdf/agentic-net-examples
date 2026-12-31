// Extract Specific Pages from PDF using PdfFileEditor
//
// Demonstrates how to extract selected pages (7, 14, 21) from a PDF file using
// Aspose.Pdf.Facades.PdfFileEditor and save them to a new PDF document.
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
        const string outputPath = "array_pages.pdf";
        int[] pagesToExtract = new int[] { 7, 14, 21 };

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using.
            PdfFileEditor editor = new PdfFileEditor();

            // Extract the specified pages and save to the output file.
            editor.Extract(inputPath, pagesToExtract, outputPath);

            Console.WriteLine($"Pages {string.Join(",", pagesToExtract)} extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}