// Extract Pages One To Three From A Pdf Into A New Pdf Using Pdffileeditor.Extract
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
        const string outputPath = "extracted_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Define the pages to extract (1‑based indexing)
            int[] pagesToExtract = new int[] { 1, 2, 3 };

            // Extract the specified pages into a new PDF file
            // NOTE: The correct overload order is (sourcePath, pageNumbers, outputPath)
            editor.Extract(inputPath, pagesToExtract, outputPath);

            Console.WriteLine($"Pages 1‑3 extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Extraction failed: {ex.Message}");
        }
    }
}
