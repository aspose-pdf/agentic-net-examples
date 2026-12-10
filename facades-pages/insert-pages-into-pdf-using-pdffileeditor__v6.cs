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
        const string sourcePath   = "source.pdf";   // PDF containing pages to insert
        const string targetPath   = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath   = "merged.pdf";   // Resulting PDF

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

        // PdfFileEditor does NOT implement IDisposable, so no using block is needed
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 4 through 8 from source.pdf into target.pdf at page 89
        // Correct overload signature: Insert(sourceFile, startPage, targetFile, endPage, insertAt, outputFile)
        editor.Insert(sourcePath, 4, targetPath, 8, 89, outputPath);

        Console.WriteLine($"Pages 4‑8 from '{sourcePath}' inserted into '{targetPath}' at page 89.");
        Console.WriteLine($"Merged document saved as '{outputPath}'.");
    }
}
