// Extract Page Range from PDF
//
// Shows how to extract consecutive pages (4‑9) from an existing PDF using
// Aspose.Pdf.Facades.PdfFileEditor and save the result as a new PDF file.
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
        const string outputPath = "range_extracted.pdf";
        const int startPage = 4;
        const int endPage = 9;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable; instantiate directly.
        PdfFileEditor editor = new PdfFileEditor();

        try
        {
            // Correct overload: Extract(sourcePath, startPage, endPage, outputPath)
            editor.Extract(inputPath, startPage, endPage, outputPath);
            Console.WriteLine($"Pages {startPage}-{endPage} extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Extraction failed: {ex.Message}");
        }
    }
}
