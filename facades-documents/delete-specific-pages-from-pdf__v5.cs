// Delete Specific Pages from PDF
//
// Shows how to remove pages 15 through 22 from a PDF file using Aspose.Pdf.Facades.PdfFileEditor
// and save the resulting trimmed document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "trimmed.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Delete pages 15 through 22 (inclusive). The Delete overload expects the pages array as the second argument.
        int[] pagesToDelete = Enumerable.Range(15, 8).ToArray(); // 15,16,17,18,19,20,21,22
        editor.Delete(inputPath, pagesToDelete, outputPath);

        Console.WriteLine($"Pages 15‑22 removed. Trimmed PDF saved to '{outputPath}'.");
    }
}
