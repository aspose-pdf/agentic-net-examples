// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 4‑5 from a source PDF into a target PDF at a specific location
// using Aspose.Pdf.Facades.PdfFileEditor and save the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // PDF containing pages 4‑5 to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath = "final.pdf";    // Resulting PDF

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

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block is required
            var editor = new PdfFileEditor();

            // Insert pages 4‑5 from source.pdf into target.pdf after page 32
            // Signature: Insert(string targetFile, int insertLocation, string sourceFile,
            //                    int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 32, sourcePath, 4, 5, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
