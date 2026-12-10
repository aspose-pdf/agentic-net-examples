// Insert PDF Pages Using PdfFileEditor
//
// Shows how to insert pages 2‑5 from a source PDF into a target PDF at a specific page number using
// Aspose.Pdf.Facades.PdfFileEditor and save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "combined.pdf";

        // Verify that both input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        var editor = new PdfFileEditor();

        // Insert pages 2‑5 from source.pdf into target.pdf at page 46 (1‑based indexing)
        // Correct overload: Insert(string targetPdf, int insertAtPage, string sourcePdf, int startPage, int endPage, string outputPdf)
        editor.Insert(targetPath, 46, sourcePath, 2, 5, outputPath);

        Console.WriteLine($"Inserted pages 2‑5 from '{sourcePath}' into '{targetPath}' at page 46.");
        Console.WriteLine($"Result saved as '{outputPath}'.");
    }
}
