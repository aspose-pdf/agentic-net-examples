// Insert Pages from One PDF into Another
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a specified position and save the result.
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
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "updated.pdf";

        // Verify that the input files exist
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

        // Insert pages 3‑7 from source.pdf into target.pdf at page 18
        // PdfFileEditor.Insert(string inputFile, int insertLocation,
        //                      string portFile, int startPage, int endPage,
        //                      string outputFile)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Insert(targetPath, 18, sourcePath, 3, 7, outputPath);

        Console.WriteLine($"Insertion complete. Updated file saved as '{outputPath}'.");
    }
}