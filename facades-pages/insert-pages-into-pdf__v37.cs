// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 5‑9 from a source PDF
// into the beginning of a target PDF and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string sourcePath = "source.pdf";   // PDF providing pages 5‑9
        const string outputPath = "combined.pdf"; // Resulting PDF

        // Verify that both source files exist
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
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 5‑9 from source.pdf into target.pdf at page 1
            // Signature: Insert(string inputFile, int insertLocation, string sourceFile,
            //                    int startPage, int endPage, string outputFile)
            // insertLocation is 1‑based; using 1 inserts after the first page (i.e., at the beginning)
            editor.Insert(targetPath, 1, sourcePath, 5, 9, outputPath);

            Console.WriteLine($"Combined PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}