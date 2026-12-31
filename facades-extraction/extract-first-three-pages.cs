// Extract First Three Pages from PDF
//
// Shows how to extract pages 1‑3 from an existing PDF file and save them as a new PDF using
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
        const string inputPath = "input.pdf";
        const string outputPath = "first_three_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable; instantiate directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Extract pages 1 through 3 (inclusive) from the source PDF.
        // Correct signature: Extract(string sourcePdfPath, int startPage, int endPage, string outputPdfPath)
        editor.Extract(inputPath, 1, 3, outputPath);

        Console.WriteLine($"Pages 1‑3 have been saved to '{outputPath}'.");
    }
}
