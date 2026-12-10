// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 2‑5 from a source PDF into a target PDF at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor.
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

        // Ensure the source and target PDFs exist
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
            // Define the page range to insert (pages 2 through 5 inclusive)
            int[] pagesToInsert = new int[] { 2, 3, 4, 5 };

            // Insert the selected pages from source.pdf into target.pdf at position 47
            // The Insert method signature is:
            //   Insert(string inputFile, int insertLocation, string sourceFile, int[] pageNumbers, string outputFile)
            // The target (inputFile) comes first, then the 1‑based insert location, then the source and its pages, then the output file.
            var editor = new PdfFileEditor();
            bool success = editor.Insert(targetPath, 47, sourcePath, pagesToInsert, outputPath);

            if (success)
                Console.WriteLine($"Inserted pages 2‑5 from '{sourcePath}' into '{targetPath}' at page 47. Result saved as '{outputPath}'.");
            else
                Console.Error.WriteLine("Page insertion reported failure.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
