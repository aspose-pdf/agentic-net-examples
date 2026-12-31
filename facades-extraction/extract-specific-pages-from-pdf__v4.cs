// Extract Pages 2‑8 from PDF using PdfFileEditor
//
// Shows how to extract a specific page range from an existing PDF file and save it as a new PDF
// using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath   = "source.pdf";
        const string outputPath   = "segment_2_8.pdf";
        const int    startPage    = 2;   // inclusive
        const int    endPage      = 8;   // inclusive

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 2‑8 (1‑based indexing) to a new PDF file
            // Correct argument order: source, startPage, endPage, output
            editor.Extract(sourcePath, startPage, endPage, outputPath);

            Console.WriteLine($"Pages {startPage}-{endPage} extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
