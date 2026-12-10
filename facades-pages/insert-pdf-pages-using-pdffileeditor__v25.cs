// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert specific pages (3‑7) from a source PDF into a target PDF at page 28
// using Aspose.Pdf.Facades.PdfFileEditor and save the result as a new file.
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

        // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block
        var editor = new PdfFileEditor();

        // Insert pages 3‑7 from source.pdf into target.pdf at page 28 and save as updated.pdf.
        // Correct overload: Insert(string inputFile, int insertLocation, string sourceFile,
        //                         int[] pageNumbers, string outputFile)
        editor.Insert(targetPath, 28, sourcePath, new[] { 3, 4, 5, 6, 7 }, outputPath);

        Console.WriteLine($"Inserted pages 3‑7 from '{sourcePath}' into '{targetPath}' at page 28. Result saved as '{outputPath}'.");
    }
}
