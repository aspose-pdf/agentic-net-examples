// Extract Specific Pages from PDF Using PdfFileEditor
//
// Demonstrates how to extract selected pages (2,4,6,8,10) from a PDF file and save them as a new
// document using Aspose.Pdf's PdfFileEditor.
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
        const string outputPath = "array_extracted.pdf";
        int[] pagesToExtract = new int[] { 2, 4, 6, 8, 10 };

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does not implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Extract the specified pages and save to the output file
            editor.Extract(inputPath, pagesToExtract, outputPath);

            Console.WriteLine($"Extracted pages saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}