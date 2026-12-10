// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 5‑9 from a source PDF into a
// target PDF at page 44 and save the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // pages 5‑9 will be taken from this file
        const string targetPath = "target.pdf";   // original document into which pages are inserted
        const string outputPath = "merged.pdf";   // result file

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

        // Insert pages 5‑9 from source.pdf into target.pdf at position 44 (after page 44, before page 45)
        // Overload: Insert(string inputFile, int insertLocation, string portFile, int startPage, int endPage, string outputFile)
        editor.Insert(targetPath, 44, sourcePath, 5, 9, outputPath);

        Console.WriteLine($"Pages 5‑9 from '{sourcePath}' inserted into '{targetPath}' at page 44.");
        Console.WriteLine($"Merged document saved as '{outputPath}'.");
    }
}
