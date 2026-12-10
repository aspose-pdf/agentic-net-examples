// Extract Specific Pages from PDF
//
// Shows how to extract pages 6 through 10 from an existing PDF file using
// Aspose.Pdf.Facades.PdfFileEditor and save the result as a new PDF.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "extracted_pages_6_10.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so no using block is required.
        PdfFileEditor editor = new PdfFileEditor();

        // Extract pages 6 through 10 (inclusive) from the source PDF and save to a new file.
        // Correct signature: Extract(string sourcePdfPath, int startPage, int endPage, string outputPdfPath)
        editor.Extract(inputPath, 6, 10, outputPath);

        Console.WriteLine($"Pages 6‑10 have been extracted to '{outputPath}'.");
    }
}
