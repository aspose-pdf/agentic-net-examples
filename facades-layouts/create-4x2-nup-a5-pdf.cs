// Create 4x2 N-up PDF with A5 Page Size
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to generate a 4 × 2 N‑up layout on A5‑sized
// pages from an existing PDF document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades layouts), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "documentA.pdf";
        const string outputPath = "nup_4x2_A5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, instantiate directly.
        var editor = new PdfFileEditor();

        // Use the correct overload of MakeNUp. The method signature is:
        // bool MakeNUp(string sourceFile, string outputFile, int rows, int columns, PageSize pageSize)
        // This creates a 4×2 N‑up layout on A5 sized pages (portrait orientation by default).
        bool success = editor.MakeNUp(
            inputPath,   // source PDF file
            outputPath,  // destination PDF file
            4,           // rows
            2,           // columns
            PageSize.A5  // target page size (portrait)
        );

        if (success)
            Console.WriteLine($"N‑up PDF saved to '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to create N‑up PDF.");
    }
}
