// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 2‑8 from a source PDF into a target PDF at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;   // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        const string sourcePath   = "source.pdf";
        const string targetPath   = "target.pdf";
        const string resultPath   = "result.pdf";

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
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 2‑8 from source.pdf into target.pdf at page 20,
            // and write the result to result.pdf.
            // Overload signature:
            // Insert(string inputFile, int insertLocation, string portFile,
            //        int startPage, int endPage, string outputFile)
            editor.Insert(
                targetPath,   // inputFile – the document into which pages will be inserted
                20,           // insertLocation – page number after which insertion occurs (1‑based)
                sourcePath,   // portFile – the document providing pages to insert
                2,            // startPage – first page to take from source
                8,            // endPage – last page to take from source
                resultPath    // outputFile – resulting PDF
            );

            Console.WriteLine($"Pages 2‑8 from '{sourcePath}' inserted into '{targetPath}' at page 20.");
            Console.WriteLine($"Result saved as '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}