// Insert Pages from One PDF into Another
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 2‑4 from a source PDF
// into a target PDF at a specific position and save the result.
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

        // Verify that the source and target PDFs exist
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
            // PdfFileEditor does not implement IDisposable, so we instantiate it directly
            var editor = new PdfFileEditor();

            // Insert pages 2‑4 from source.pdf into target.pdf at page 33 and save as updated.pdf.
            // Correct overload: Insert(targetFile, insertLocation, sourceFile, startPage, endPage, outputFile)
            bool success = editor.Insert(targetPath, 33, sourcePath, 2, 4, outputPath);

            if (success)
                Console.WriteLine($"Insertion completed. Updated file saved as '{outputPath}'.");
            else
                Console.Error.WriteLine("Insertion failed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
