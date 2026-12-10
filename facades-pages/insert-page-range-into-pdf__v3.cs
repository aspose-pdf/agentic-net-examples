// Insert Page Range into PDF at Specific Position
//
// Demonstrates how to insert pages 3‑6 from a source PDF into a target PDF at page 68 using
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
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "updated.pdf";

        // Verify input files exist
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

        // Use PdfFileEditor.Insert – the correct overload for inserting a page range.
        // Signature: Insert(string inputFile, int insertLocation, string sourceFile,
        //                  int startPage, int endPage, string outputFile)
        // All page numbers are 1‑based.
        var editor = new PdfFileEditor();
        bool ok = editor.Insert(targetPath, 68, sourcePath, 3, 6, outputPath);

        if (ok)
            Console.WriteLine($"Inserted pages 3‑6 from '{sourcePath}' into '{outputPath}' at position 68.");
        else
            Console.Error.WriteLine("Failed to insert pages.");
    }
}
