// Insert Pages from One PDF into Another Using PdfFileEditor
//
// Demonstrates how to insert pages 3‑9 from a source PDF into a target PDF at page 59 and save the
// merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using System.Linq;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "merged.pdf";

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

        // Prepare the page range 3‑9 (inclusive) as an int[]
        int[] sourcePages = Enumerable.Range(3, 7).ToArray(); // 3,4,5,6,7,8,9

        // Insert the selected pages from source.pdf into target.pdf at page 59 (1‑based indexing)
        // Correct overload: Insert(targetFile, insertLocation, sourceFile, pageNumbers, outputFile)
        bool ok = editor.Insert(targetPath, 59, sourcePath, sourcePages, outputPath);

        if (ok)
        {
            Console.WriteLine($"Inserted pages 3‑9 from '{sourcePath}' into '{targetPath}' at page 59. Saved as '{outputPath}'.");
        }
        else
        {
            Console.Error.WriteLine("Insert operation failed.");
        }
    }
}
