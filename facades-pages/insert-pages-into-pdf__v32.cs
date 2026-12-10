// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 5‑9 from a source PDF into a
// target PDF at page 111 and save the combined document.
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
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Pages to insert from source.pdf (5‑9 inclusive)
            int[] pagesToInsert = new int[] { 5, 6, 7, 8, 9 };

            // Insert the selected pages into target.pdf at page 111 and write the result to combined.pdf.
            // Correct overload for Aspose.Pdf 26.9.0:
            //   Insert(string sourceFile, int insertAtPage, string targetFile, int[] sourcePages, string outputFile)
            editor.Insert(sourcePath, 111, targetPath, pagesToInsert, outputPath);

            Console.WriteLine($"Pages 5‑9 from '{sourcePath}' inserted into '{targetPath}' at page 111.");
            Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
