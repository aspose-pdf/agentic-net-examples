// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 3‑9 from a source PDF into a
// target PDF at page 119 and save the merged document.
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

        // Verify that both input files exist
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

        // Create the PdfFileEditor (it does NOT implement IDisposable)
        var editor = new PdfFileEditor();

        // Insert pages 3‑9 from source.pdf into target.pdf at position 119 and save as merged.pdf
        // Correct overload: Insert(string targetFile, int insertAtPage, string sourceFile, int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 119, sourcePath, 3, 9, outputPath);

        Console.WriteLine($"Pages 3‑9 from '{sourcePath}' inserted into '{targetPath}' at position 119.");
        Console.WriteLine($"Merged PDF saved as '{outputPath}'.");
    }
}
