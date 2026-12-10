// Insert Pages from One PDF into Another
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 2‑6 from a source PDF
// into a target PDF at a specific page position and save the result.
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
        const string outputPath = "final.pdf";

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
            // Create the PdfFileEditor (does NOT implement IDisposable)
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 2‑6 from source.pdf into target.pdf at page 27,
            // and save the result as final.pdf.
            // Overload signature:
            // Insert(string inputFile, int insertLocation, string portFile,
            //        int startPage, int endPage, string outputFile)
            editor.Insert(
                targetPath,      // inputFile (the document into which pages will be inserted)
                27,              // insertLocation (page number where insertion occurs)
                sourcePath,      // portFile (the document providing pages)
                2,               // startPage (first page to take from source)
                6,               // endPage   (last page to take from source)
                outputPath);     // outputFile (resulting document)

            Console.WriteLine($"Pages 2‑6 from '{sourcePath}' inserted into '{targetPath}' at page 27.");
            Console.WriteLine($"Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}