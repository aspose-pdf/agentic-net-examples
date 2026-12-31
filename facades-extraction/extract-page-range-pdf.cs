// Extract Pages 30‑40 from PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract a consecutive page range
// (pages 30 to 40) from an existing PDF and save it as a new document.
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
        const string outputPath = "range30_40.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable; instantiate it directly.
        PdfFileEditor editor = new PdfFileEditor();
        editor.Extract(sourcePath, 30, 40, outputPath);

        Console.WriteLine($"Pages 30‑40 extracted to '{outputPath}'.");
    }
}