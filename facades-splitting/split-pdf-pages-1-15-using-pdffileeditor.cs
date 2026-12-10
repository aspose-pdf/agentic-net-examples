// Split PDF Pages 1-15 Using PdfFileEditor
//
// Demonstrates how to split a PDF from the first page up to a specified end page (15) using
// Aspose.Pdf.Facades.PdfFileEditor and save the segment to a new file.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "input.pdf";
        const string outputPath = "segment_1_15.pdf";
        const int endPage = 15; // split from first page up to this page (inclusive)

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so do NOT use a using block.
            PdfFileEditor editor = new PdfFileEditor();

            // SplitFromFirst overload: (string sourceFile, int endPage, string outputFile)
            editor.SplitFromFirst(sourcePath, endPage, outputPath);

            Console.WriteLine($"Pages 1‑{endPage} saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split: {ex.Message}");
        }
    }
}