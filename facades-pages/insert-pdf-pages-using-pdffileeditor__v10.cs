// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a specific location and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

        // Verify that the source and target files exist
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

        // PdfFileEditor does not implement IDisposable, so no using block is required
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 3‑7 from source.pdf into target.pdf at page 80
        // The overload signature is:
        // Insert(string inputFile, int insertLocation, string portFile, int startPage, int endPage, string outputFile)
        editor.Insert(
            inputFile: targetPath,
            insertLocation: 80,
            portFile: sourcePath,
            startPage: 3,
            endPage: 7,
            outputFile: resultPath);

        Console.WriteLine($"Pages 3‑7 from '{sourcePath}' inserted into '{targetPath}' at page 80. Result saved as '{resultPath}'.");
    }
}