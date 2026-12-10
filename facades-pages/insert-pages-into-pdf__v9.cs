// Insert Pages from One PDF into Another
//
// Shows how to insert pages 6‑8 from a source PDF into a target PDF at page 45 using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // pages 6‑8 will be taken from this file
        const string targetPath = "target.pdf";   // pages will be inserted into this file
        const string resultPath = "result.pdf";   // final output file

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

        // Use PdfFileEditor.Insert overload that writes to a new file.
        // Signature: Insert(string inputFile, int insertLocation, string sourceFile, int[] pageNumbers, string outputFile)
        var editor = new PdfFileEditor();
        bool ok = editor.Insert(targetPath, 45, sourcePath, new[] { 6, 7, 8 }, resultPath);

        if (ok)
        {
            Console.WriteLine($"Pages 6‑8 from '{sourcePath}' inserted into '{targetPath}' at page 45.");
            Console.WriteLine($"Result saved as '{resultPath}'.");
        }
        else
        {
            Console.Error.WriteLine("Insert operation failed.");
        }
    }
}
