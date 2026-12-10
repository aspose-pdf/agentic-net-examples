// Insert Pages into PDF using PdfFileEditor
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 1‑3 from a source PDF into a
// target PDF at page 13 and save the result.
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
        const string outputPath = "updated.pdf";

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

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block
            var editor = new PdfFileEditor();

            // Insert pages 1‑3 from source.pdf into target.pdf at page 13
            // Correct overload: Insert(targetFile, insertAtPage, sourceFile, startPage, endPage, outputFile)
            bool success = editor.Insert(targetPath, 13, sourcePath, 1, 3, outputPath);

            if (success)
                Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
            else
                Console.Error.WriteLine("Page insertion failed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
