// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 3‑8 from a source PDF into a target PDF at a specific location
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
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "final.pdf";

        // Ensure input files exist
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

        // PdfFileEditor does not implement IDisposable, so no using block is needed
        var editor = new PdfFileEditor();

        // Insert pages 3‑8 from source.pdf into target.pdf at page 57 and save as final.pdf
        // Correct overload: Insert(string targetFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 57, sourcePath, 3, 8, outputPath);

        Console.WriteLine($"Insertion complete. Output saved to '{outputPath}'.");
    }
}
