// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert a range of pages from a source PDF into a target PDF at a specific
// position using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath   = "target.pdf";
        const string sourcePath   = "source.pdf";
        const string outputPath   = "updated.pdf";
        const int    insertAtPage = 48;   // position in target where pages will be inserted
        const int    startPage    = 4;    // first page from source to insert
        const int    endPage      = 9;    // last page from source to insert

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
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 4‑9 from source.pdf into target.pdf at page 48,
            // and save the result as updated.pdf
            editor.Insert(
                inputFile:      targetPath,
                insertLocation: insertAtPage,
                portFile:       sourcePath,
                startPage:      startPage,
                endPage:        endPage,
                outputFile:     outputPath
            );

            Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at position {insertAtPage}. Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}