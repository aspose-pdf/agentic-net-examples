// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert pages 5‑7 from a source PDF into a target PDF at a specific location
// using Aspose.Pdf.Facades.PdfFileEditor and save the combined document.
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
        const string outputPath = "combined.pdf";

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
            // Copy the target PDF to the output path; the insertion will be performed on this copy.
            File.Copy(targetPath, outputPath, true);

            // PdfFileEditor does not require explicit disposal, but using a using‑statement is safe.
            var editor = new PdfFileEditor();

            // Insert pages 5‑7 from source.pdf into the copied target PDF at page 21.
            // Correct overload signature:
            //   Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 21, sourcePath, 5, 7, outputPath);

            Console.WriteLine($"Inserted pages 5‑7 from '{sourcePath}' into '{targetPath}' at page 21. Saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
