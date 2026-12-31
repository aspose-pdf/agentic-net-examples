// Extract Specific Page Range from PDF
//
// Demonstrates how to extract pages 10‑20 from an existing PDF using
// Aspose.Pdf.Facades.PdfFileEditor and save them as a new file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string outputPath = "selected_range.pdf";

        // Verify the source PDF exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable; instantiate directly
        PdfFileEditor editor = new PdfFileEditor();

        // Extract pages 10 through 20 (inclusive) from the source PDF
        // Correct signature: Extract(string sourceFile, int startPage, int endPage, string outputFile)
        editor.Extract(sourcePath, 10, 20, outputPath);

        Console.WriteLine($"Pages 10‑20 have been saved to '{outputPath}'.");
    }
}
