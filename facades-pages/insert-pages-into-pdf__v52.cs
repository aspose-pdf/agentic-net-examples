// Insert Pages from One PDF into Another
//
// Shows how to insert pages 2‑6 from a source PDF into a target PDF at page 41 using
// Aspose.Pdf.Facades.PdfFileEditor.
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
            // Use PdfFileEditor – the correct class for inserting pages.
            var editor = new PdfFileEditor();

            // Insert pages 2‑6 from source.pdf into target.pdf at page 41 (1‑based index).
            // Overload: Insert(string targetFile, int insertLocation, string sourceFile,
            //                int startPage, int endPage, string outputFile)
            bool ok = editor.Insert(targetPath, 41, sourcePath, 2, 6, outputPath);

            if (ok)
                Console.WriteLine($"Inserted pages 2‑6 from '{sourcePath}' into '{targetPath}' at page 41. Result saved as '{outputPath}'.");
            else
                Console.WriteLine("Insert operation reported failure.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
