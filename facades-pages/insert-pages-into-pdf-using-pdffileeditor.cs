// Insert Pages from One PDF into Another
//
// Shows how to insert pages 3‑7 from a source PDF into a target PDF at page 5 using
// Aspose.Pdf.Facades.PdfFileEditor.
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

        // Verify that the input files exist before proceeding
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

            // Insert pages 3‑7 from source.pdf into target.pdf at page 5
            // Overload signature:
            // Insert(string inputFile, int insertLocation, string portFile,
            //        int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, 5, sourcePath, 3, 7, outputPath);

            Console.WriteLine($"Pages inserted successfully. Result saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}