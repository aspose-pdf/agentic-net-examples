// Extract Page Range from PDF using PdfFileEditor
//
// Shows how to extract pages 1 through 5 from an existing PDF file and save them as a new PDF using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "range_output.pdf";
        const int startPage = 1;
        const int endPage = 5;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block.
            PdfFileEditor editor = new PdfFileEditor();

            // Correct overload: Extract(sourceFile, startPage, endPage, outputFile)
            editor.Extract(inputPath, startPage, endPage, outputPath);

            Console.WriteLine($"Pages {startPage}-{endPage} extracted to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during extraction: {ex.Message}");
        }
    }
}
