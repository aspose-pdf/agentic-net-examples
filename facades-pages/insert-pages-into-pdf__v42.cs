// Insert Pages from One PDF into Another
//
// Shows how to insert pages 2‑6 from a source PDF into a target PDF at page 17 using
// Aspose.Pdf.Facades.PdfFileEditor.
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
        const string outputPath = "final.pdf";

        // Verify that the source and target PDFs exist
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

        // Insert pages 2‑6 from source.pdf into target.pdf at page 17 (1‑based index)
        // PdfFileEditor.Insert(string inputFile, int insertLocation,
        //                      string portFile, int startPage, int endPage,
        //                      string outputFile)
        var editor = new PdfFileEditor();
        bool success = editor.Insert(targetPath, 17, sourcePath, 2, 6, outputPath);

        if (!success)
        {
            Console.Error.WriteLine("Failed to insert pages.");
            return;
        }

        Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
    }
}
