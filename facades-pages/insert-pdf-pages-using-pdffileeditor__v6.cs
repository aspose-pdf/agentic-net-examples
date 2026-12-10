// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert a range of pages from one PDF file into another at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor.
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

        // PdfFileEditor does not implement IDisposable; instantiate directly
        var editor = new PdfFileEditor();

        // Insert pages 5‑8 from source.pdf into target.pdf at page 57 and save as final.pdf
        // Correct overload signature: Insert(string inputFile, int insertLocation,
        //                                 string portFile, int startPage, int endPage,
        //                                 string outputFile)
        editor.Insert(targetPath, 57, sourcePath, 5, 8, outputPath);

        Console.WriteLine($"Inserted pages 5‑8 from '{sourcePath}' into '{targetPath}' at page 57. Output saved as '{outputPath}'.");
    }
}
