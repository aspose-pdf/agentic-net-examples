// Extract Specific Pages from PDF using PdfFileEditor
//
// Demonstrates how to extract pages 14, 28, and 42 from an existing PDF and save them as a new
// document using Aspose.Pdf's PdfFileEditor.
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
        const string outputPath = "three_pages.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap in a using block
        PdfFileEditor editor = new PdfFileEditor();

        // Pages are 1‑based in Aspose.Pdf; specify the pages to extract
        int[] pagesToExtract = new int[] { 14, 28, 42 };

        // Correct overload: source file, pages array, destination file
        editor.Extract(inputPath, pagesToExtract, outputPath);

        Console.WriteLine($"Pages 14, 28, 42 have been extracted to '{outputPath}'.");
    }
}
