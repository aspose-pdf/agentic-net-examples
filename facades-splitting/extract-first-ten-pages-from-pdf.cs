// Extract First Ten Pages from PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract pages 1‑10 from an existing
// PDF and save them as a new document.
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
        const string outputPath = "first_ten_pages.pdf";

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 1 through 10 (inclusive) to a new PDF file
            // Correct signature: Extract(string sourceFile, int startPage, int endPage, string outputFile)
            editor.Extract(sourcePath, 1, 10, outputPath);

            Console.WriteLine($"Extracted pages 1‑10 to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
