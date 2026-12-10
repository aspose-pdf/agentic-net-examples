// Insert Pages from One PDF into Another
//
// Demonstrates how to insert a range of pages from a source PDF into a target PDF at a specific
// position using Aspose.Pdf.Facades.PdfFileEditor.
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
        const string outputPath = "combined.pdf";

        // Verify that the input files exist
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

        // PdfFileEditor does NOT implement IDisposable, so no using block is needed
        var editor = new PdfFileEditor();

        // Insert pages 5‑9 from source.pdf into target.pdf at page 6.
        // Correct overload: Insert(target, insertLocation, source, startPage, endPage, output)
        bool success = editor.Insert(targetPath, 6, sourcePath, 5, 9, outputPath);
        if (!success)
        {
            Console.Error.WriteLine("Insert operation failed.");
            return;
        }

        Console.WriteLine($"Combined PDF saved to '{outputPath}'.");
    }
}
