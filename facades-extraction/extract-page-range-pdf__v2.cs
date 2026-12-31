// Extract Pages 22‑28 from PDF
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to extract a consecutive page range (22‑28)
// from an existing PDF and save it as a new document.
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
        const string outputPath = "range22_28.pdf";

        // Verify the source PDF exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate normally
            PdfFileEditor editor = new PdfFileEditor();

            // Extract pages 22 through 28 (inclusive) from the source PDF
            // Correct signature: Extract(string sourceFile, int startPage, int endPage, string outputFile)
            editor.Extract(sourcePath, 22, 28, outputPath);

            Console.WriteLine($"Pages 22‑28 extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
