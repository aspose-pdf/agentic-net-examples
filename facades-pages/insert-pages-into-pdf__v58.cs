// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 2‑5 of a source PDF into a
// target PDF at page 56 and save the combined document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input file paths
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "combined.pdf";

        // Verify that source and target PDFs exist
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

        // Create the PdfFileEditor (does NOT implement IDisposable, so no using block).
        var editor = new PdfFileEditor();

        // Insert pages 2‑5 from source.pdf into target.pdf at page 56 and save as combined.pdf.
        // Overload: Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
        bool success = editor.Insert(targetPath, 56, sourcePath, 2, 5, outputPath);

        if (success)
            Console.WriteLine($"Pages 2‑5 from '{sourcePath}' inserted into '{targetPath}' at position 56. Result saved as '{outputPath}'.");
        else
            Console.Error.WriteLine("Failed to insert pages.");
    }
}
