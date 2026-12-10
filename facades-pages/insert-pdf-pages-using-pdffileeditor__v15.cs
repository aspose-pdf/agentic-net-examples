// Insert PDF Pages Using PdfFileEditor
//
// Shows how to insert pages 5‑8 from a source PDF into a target PDF at page 116 and save the result
// as a combined PDF using Aspose.Pdf.Facades.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath   = "source.pdf";   // PDF containing pages to insert (5‑8)
        const string targetPath   = "target.pdf";   // PDF into which pages will be inserted
        const string outputPath   = "combined.pdf"; // Resulting PDF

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
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Insert pages 5‑8 from source.pdf into target.pdf at page 116.
            // Correct signature: Insert(sourceFile, startPage, targetFile, endPage, insertAtPage, outputFile)
            editor.Insert(sourcePath, 5, targetPath, 8, 116, outputPath);

            Console.WriteLine($"Pages 5‑8 from '{sourcePath}' inserted into '{targetPath}' at page 116.");
            Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
