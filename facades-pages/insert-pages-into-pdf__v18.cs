// Insert Pages from One PDF into Another
//
// Demonstrates using Aspose.Pdf.Facades.PdfFileEditor to insert pages 2‑6 from a source PDF into a
// target PDF at page 63 and save the result as a new file.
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

        // Ensure the source and target files exist before proceeding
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
            // PdfFileEditor does NOT implement IDisposable, so we do NOT wrap it in a using block
            var editor = new PdfFileEditor();

            // Insert pages 2‑6 from source.pdf into target.pdf at page 63
            // Signature: Insert(targetFile, insertLocation, sourceFile, startPage, endPage, outputFile)
            editor.Insert(targetPath, 63, sourcePath, 2, 6, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
