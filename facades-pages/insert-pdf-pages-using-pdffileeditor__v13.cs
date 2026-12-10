// Insert PDF Pages Using PdfFileEditor
//
// Shows how to insert pages 4‑9 from a source PDF into a target PDF at a specific location using
// Aspose.Pdf.Facades.PdfFileEditor and save the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages 4‑9 to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath = "merged.pdf";   // Resulting PDF

        // Verify that input files exist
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

        // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
        var editor = new PdfFileEditor();

        // Insert pages 4‑9 from source.pdf into target.pdf at page 94 (1‑based indexing)
        // Correct overload signature: Insert(targetFile, insertLocation, sourceFile, startPage, endPage, outputFile)
        bool inserted = editor.Insert(targetPath, 94, sourcePath, 4, 9, outputPath);

        if (inserted)
        {
            Console.WriteLine($"Pages 4‑9 from '{sourcePath}' inserted into '{targetPath}' at page 94.");
            Console.WriteLine($"Merged PDF saved as '{outputPath}'.");
        }
        else
        {
            Console.Error.WriteLine("Failed to insert pages. Check that page numbers are within the source/target range.");
        }
    }
}
