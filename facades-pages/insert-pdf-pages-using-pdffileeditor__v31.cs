// Insert PDF Pages Using PdfFileEditor
//
// Shows how to insert pages 3‑6 from a source PDF into a target PDF at page 47 using
// Aspose.Pdf.Facades.PdfFileEditor and save the result as a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // Facades API contains PdfFileEditor

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string outputPath = "final.pdf";

        // Verify that both input files exist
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
            // PdfFileEditor does NOT implement IDisposable, so no using block
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 3‑6 from source.pdf into target.pdf at page 47
            // Overload: Insert(string inputFile, int insertLocation,
            //                  string portFile, int startPage, int endPage,
            //                  string outputFile)
            // insertLocation is 1‑based; 47 means the new pages will appear before the original page 47.
            editor.Insert(targetPath, 47, sourcePath, 3, 6, outputPath);

            Console.WriteLine($"Pages inserted successfully. Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}