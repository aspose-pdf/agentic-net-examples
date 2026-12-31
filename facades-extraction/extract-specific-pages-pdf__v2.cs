// Extract Specific Pages from PDF using PdfFileEditor
//
// Demonstrates how to extract selected pages (3, 6, 9, 12) from an existing PDF and save them as a
// new document using Aspose.Pdf's PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "document.pdf";
        const string outputPath = "specific_set.pdf";

        // Verify source file exists
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Pages to extract (Aspose.Pdf uses 1‑based page numbers)
        int[] pagesToExtract = new int[] { 3, 6, 9, 12 };

        try
        {
            // Correct argument order: source, pages array, destination
            editor.Extract(sourcePath, pagesToExtract, outputPath);
            Console.WriteLine($"Pages {string.Join(",", pagesToExtract)} saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Extraction failed: {ex.Message}");
        }
    }
}
