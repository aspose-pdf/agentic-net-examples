// Insert Pages from Source PDF into Target PDF
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 6‑9 from a source PDF
// into a target PDF at a specific page position and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        const string targetPath   = "target.pdf";   // document into which pages will be inserted
        const string sourcePath   = "source.pdf";   // document providing pages 6‑9
        const string outputPath   = "combined.pdf"; // result file

        // Verify that both input files exist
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

        // Create the editor (PdfFileEditor does NOT implement IDisposable)
        Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

        // Insert pages 6‑9 from source.pdf into target.pdf at page 86
        // Overload: Insert(string inputFile, int insertLocation, string portFile,
        //                  int startPage, int endPage, string outputFile)
        editor.Insert(
            targetPath,   // inputFile (the document that receives the pages)
            86,           // insertLocation (page number where insertion starts)
            sourcePath,   // portFile (the document providing pages)
            6,            // startPage (first page to copy from source)
            9,            // endPage   (last page to copy from source)
            outputPath    // outputFile (resulting combined document)
        );

        Console.WriteLine($"Pages 6‑9 from '{sourcePath}' inserted into '{targetPath}' at page 86.");
        Console.WriteLine($"Combined document saved as '{outputPath}'.");
    }
}