// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 2‑5 from a source PDF into a target PDF at a specific location
// and save the result using Aspose.Pdf.Facades.PdfFileEditor.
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
        const string outputPath = "final.pdf";

        // Verify input files exist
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

        // PdfFileEditor does not have BindPdf/Save methods. Use the Insert overload that works directly on file paths.
        // Insert(source pages 2‑5) into target at page 22 and write the result to outputPath.
        // Overload signature: Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
        var editor = new PdfFileEditor();
        int insertAt = 22;          // 1‑based page number where insertion starts
        int startPage = 2;          // first page to take from source
        int endPage = 5;            // last page to take from source (inclusive)

        bool success = editor.Insert(targetPath, insertAt, sourcePath, startPage, endPage, outputPath);
        if (!success)
        {
            Console.Error.WriteLine("Failed to insert pages.");
            return;
        }

        Console.WriteLine($"Inserted pages {startPage}-{endPage} from '{sourcePath}' into '{targetPath}' at page {insertAt}. Saved as '{outputPath}'.");
    }
}
