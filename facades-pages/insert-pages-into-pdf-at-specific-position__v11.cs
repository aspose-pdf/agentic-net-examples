// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert selected pages from a source
// PDF into a target PDF at a specific page number and save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath = "combined.pdf"; // Desired result file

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

        // Create the editor (PdfFileEditor does NOT implement IDisposable)
        var editor = new PdfFileEditor();

        // Pages to take from the source PDF (1‑based indexing)
        int[] pagesToInsert = new int[] { 1, 2, 3 };

        // Insert the specified pages from source.pdf into target.pdf at page 91
        // Correct overload: Insert(string targetFile, int insertLocation, string sourceFile, int[] sourcePages, string outputFile)
        bool success = editor.Insert(targetPath, 91, sourcePath, pagesToInsert, outputPath);

        if (!success)
        {
            Console.Error.WriteLine("Insert operation failed.");
            return;
        }

        Console.WriteLine($"Pages 1‑3 from '{sourcePath}' inserted into '{targetPath}' at position 91.");
        Console.WriteLine($"Result saved as '{outputPath}'.");
    }
}
