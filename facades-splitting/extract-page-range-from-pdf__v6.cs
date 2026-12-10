// Extract Specific Page Range from PDF
//
// Shows how to extract pages 15 through 20 from an existing PDF and save them as a new PDF using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "input.pdf";
        const string outputPath = "extracted_15_20.pdf";
        const int startPage = 15;
        const int endPage   = 20;

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block.
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 15 through 20 (inclusive) and save to a new PDF.
            // Correct overload: Extract(string sourceFile, int startPage, int endPage, string outputFile)
            editor.Extract(sourcePath, startPage, endPage, outputPath);

            Console.WriteLine($"Pages {startPage}-{endPage} extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
