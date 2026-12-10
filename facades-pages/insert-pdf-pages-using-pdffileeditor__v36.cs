// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 1‑6 from a source PDF
// into a target PDF at page 18 and save the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "updated.pdf";

        // Verify that the source and target files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        // Create the PdfFileEditor instance (does NOT implement IDisposable)
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 1‑6 from source.pdf into target.pdf at page 18.
        // The overload signature is:
        // Insert(string inputFile, int insertLocation, string portFile,
        //        int startPage, int endPage, string outputFile)
        // insertLocation is 1‑based; pages are inserted before that page.
        editor.Insert(targetPath, 18, sourcePath, 1, 6, outputPath);

        Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
    }
}