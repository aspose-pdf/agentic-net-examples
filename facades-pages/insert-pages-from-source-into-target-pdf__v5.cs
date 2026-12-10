// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert a range of pages from a source
// PDF into a target PDF at a specified position and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "updated.pdf";

        // Insert location in the target PDF (1‑based page number)
        const int insertAtPage = 98;

        // Page range to take from the source PDF (inclusive, 1‑based)
        const int startPage = 2;
        const int endPage   = 5;

        // Verify that the input files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 2‑5 from source.pdf into target.pdf at page 98,
            // and save the result as updated.pdf
            editor.Insert(targetPath, insertAtPage, sourcePath, startPage, endPage, outputPath);

            Console.WriteLine($"Insertion completed. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}