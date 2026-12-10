// Insert Pages from Source PDF into Target PDF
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

        // Pages 2‑4 from the source PDF
        int[] pagesToInsert = new int[] { 2, 3, 4 };

        // Insert after page 118 of the target PDF
        int insertAfterPage = 118;

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block
            PdfFileEditor editor = new PdfFileEditor();

            // Correct overload order: sourceFile, targetPageNumber, targetFile, sourcePages, outputFile
            editor.Insert(sourcePath, insertAfterPage, targetPath, pagesToInsert, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
