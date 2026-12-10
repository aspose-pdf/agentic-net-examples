// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 5‑7 from a source PDF into a target PDF at a specific location
// using Aspose.Pdf.Facades.PdfFileEditor and save the merged document.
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
        const string outputPath = "merged.pdf";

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

        // PdfFileEditor does NOT implement IDisposable; instantiate directly
        var editor = new PdfFileEditor();

        // Insert pages 5‑7 from source.pdf into target.pdf at page 34
        // Correct overload: Insert(targetFile, insertLocation, sourceFile, startPage, endPage, outputFile)
        bool success = editor.Insert(targetPath, 34, sourcePath, 5, 7, outputPath);

        if (success)
        {
            Console.WriteLine($"Inserted pages 5‑7 from '{sourcePath}' into '{targetPath}' at page 34. Saved as '{outputPath}'.");
        }
        else
        {
            Console.Error.WriteLine("Failed to insert pages. Check that page numbers are within the source/target document ranges.");
        }
    }
}
