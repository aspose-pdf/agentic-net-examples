// Extract Specific Pages from PDF
//
// Shows how to extract pages 7 through 14 from an existing PDF and save them as a new PDF file
// using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "stream_7_14.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, so it is not wrapped in a using block.
        PdfFileEditor editor = new PdfFileEditor();

        // Correct overload: Extract(string sourcePdfPath, int startPage, int endPage, string outputPdfPath)
        // Extract pages 7 through 14 (inclusive) and save to the specified output file.
        editor.Extract(inputPath, 7, 14, outputPath);

        Console.WriteLine($"Pages 7‑14 extracted to '{outputPath}'.");
    }
}