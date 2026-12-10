// Insert Pages from One PDF into Another
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 4‑8 from a source PDF
// into a target PDF at a specific location and save the merged document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        const string targetPath   = "target.pdf";
        const string sourcePath   = "source.pdf";
        const string outputPath   = "merged.pdf";

        // Verify that input files exist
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
            // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 4‑8 from source.pdf into target.pdf at page 24,
            // and save the result as merged.pdf.
            // Overload signature:
            // Insert(string inputFile, int insertLocation, string portFile,
            //        int startPage, int endPage, string outputFile)
            editor.Insert(
                targetPath,   // inputFile (the document into which pages will be inserted)
                24,           // insertLocation (page number where insertion starts)
                sourcePath,   // portFile (the document providing pages)
                4,            // startPage (first page to take from source)
                8,            // endPage   (last page to take from source)
                outputPath    // outputFile (resulting merged document)
            );

            Console.WriteLine($"Pages 4‑8 from '{sourcePath}' inserted into '{targetPath}' at page 24.");
            Console.WriteLine($"Merged document saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}