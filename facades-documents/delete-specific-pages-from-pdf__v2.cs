// Delete Specific Pages from PDF
//
// Shows how to remove selected pages (pages 2 and 4) from a PDF file using
// Aspose.Pdf.Facades.PdfFileEditor and save the resulting document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate normally
            PdfFileEditor editor = new PdfFileEditor();

            // Delete pages 2 and 4 (Aspose.Pdf uses 1‑based page numbers)
            // Correct overload: Delete(string sourceFile, int[] pages, string outputFile)
            editor.Delete(inputPath, new int[] { 2, 4 }, outputPath);

            Console.WriteLine($"Pages 2 and 4 deleted. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
