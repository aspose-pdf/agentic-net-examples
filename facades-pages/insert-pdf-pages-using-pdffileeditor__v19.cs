// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a specific location and save the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF to take pages from
        const string targetPath = "target.pdf";   // PDF to insert pages into
        const string outputPath = "merged.pdf";   // Resulting PDF

        // Ensure input files exist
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

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
        var editor = new PdfFileEditor();

        // Insert pages 3‑8 from source.pdf into target.pdf after page 14 and save as merged.pdf
        // Correct overload: Insert(string inputFile, int insertLocation, string sourceFile,
        //                         int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 14, sourcePath, 3, 8, outputPath);

        Console.WriteLine($"Inserted pages 3‑8 from '{sourcePath}' into '{targetPath}' at page 14. Saved as '{outputPath}'.");
    }
}
