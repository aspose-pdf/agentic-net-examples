// Extract Specific Pages to New PDF
//
// Demonstrates how to extract pages 9, 18, and 27 from an existing PDF and save them as a new
// document using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "three_step_pages.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 9, 18, and 27 into a new PDF
            int[] pagesToExtract = new int[] { 9, 18, 27 };
            // Correct argument order: source file, pages array, destination file
            editor.Extract(inputPath, pagesToExtract, outputPath);

            Console.WriteLine($"Pages extracted successfully to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
