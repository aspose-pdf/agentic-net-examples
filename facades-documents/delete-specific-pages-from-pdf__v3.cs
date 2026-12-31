// Delete Pages 10‑15 from a PDF using PdfFileEditor
//
// Demonstrates how to remove a range of pages (10 through 15) from an existing PDF file and save
// the result using Aspose.Pdf's PdfFileEditor.Delete method.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Delete pages 10 through 15 (inclusive). The Delete overload expects the page numbers
        // array as the second argument and the output file path as the third argument.
        int[] pagesToDelete = new int[] { 10, 11, 12, 13, 14, 15 };
        editor.Delete(inputPath, pagesToDelete, outputPath);

        Console.WriteLine($"Pages 10‑15 removed. Output saved to '{outputPath}'.");
    }
}
