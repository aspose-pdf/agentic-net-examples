// Insert Pages into PDF at Specific Position
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 1‑4 from a source PDF
// into a target PDF at page 102 and save the result as a new file.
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
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 1‑4 from source.pdf into target.pdf at page 102
            // The page numbers array is 1‑based as required by Aspose.Pdf
            int[] pagesToInsert = new int[] { 1, 2, 3, 4 };
            int insertPosition = 102; // Insert before this page number in the target

            // Correct overload: Insert(sourcePdfPath, startPage, targetPdfPath, pages, outputPdfPath)
            editor.Insert(sourcePath, insertPosition, targetPath, pagesToInsert, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
