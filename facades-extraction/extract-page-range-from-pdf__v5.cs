// Extract Specific Page Range from PDF
//
// Shows how to extract pages 12 through 18 from an existing PDF using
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
        const string inputPath  = "input.pdf";
        const string outputPath = "range12_18.pdf";

        // Verify the source PDF exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly.
        PdfFileEditor editor = new PdfFileEditor();

        // Extract pages 12 through 18 (inclusive) and save to a new PDF file.
        // Signature: Extract(string sourceFile, int startPage, int endPage, string outputFile)
        editor.Extract(inputPath, 12, 18, outputPath);

        Console.WriteLine($"Pages 12‑18 extracted to '{outputPath}'.");
    }
}
