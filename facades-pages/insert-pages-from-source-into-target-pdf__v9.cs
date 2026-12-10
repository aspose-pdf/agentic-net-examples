// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert specific pages (2‑6) from a
// source PDF into a target PDF at page 60 and save the result as a new file.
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
        const string resultPath = "result.pdf";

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

        // PdfFileEditor does not implement IDisposable, so we instantiate it directly
        var editor = new PdfFileEditor();

        // Insert pages 2‑6 from source.pdf into target.pdf at page 60 and save as result.pdf.
        // Correct overload (Aspose.PDF 26.9.0+):
        //   Insert(string inputFile, int insertLocation, string sourceFile, int[] pageNumbers, string outputFile)
        int[] pagesToInsert = new[] { 2, 3, 4, 5, 6 };
        bool success = editor.Insert(targetPath, 60, sourcePath, pagesToInsert, resultPath);

        if (!success)
        {
            Console.Error.WriteLine("Page insertion failed.");
            return;
        }

        Console.WriteLine($"Insertion complete. Result saved to '{resultPath}'.");
    }
}
