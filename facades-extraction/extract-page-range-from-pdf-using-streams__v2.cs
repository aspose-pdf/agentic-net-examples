// Extract Page Range 5-10 from PDF
//
// Demonstrates how to extract pages 5 through 10 from a PDF file using
// Aspose.Pdf.Facades.PdfFileEditor and save the result to a new PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";          // source PDF file
        const string outputPath = "stream_range5_10.pdf"; // destination file for pages 5‑10

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable – no using block needed
        PdfFileEditor editor = new PdfFileEditor();

        // Extract pages 5 through 10 using the overload:
        // Extract(string sourcePath, int startPage, int endPage, string outputPath)
        editor.Extract(inputPath, 5, 10, outputPath);

        Console.WriteLine($"Pages 5‑10 extracted to '{outputPath}'.");
    }
}