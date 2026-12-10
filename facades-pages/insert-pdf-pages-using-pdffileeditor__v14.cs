// Insert PDF Pages Using PdfFileEditor
//
// Demonstrates how to insert a range of pages from one PDF into another at a specific position
// using Aspose.Pdf.Facades.PdfFileEditor.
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
        const string outputPath = "updated.pdf";
        const int startPage = 2;
        const int endPage = 5;
        const int insertAtPage = 108;

        // Verify that the source and target PDFs exist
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
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            var editor = new PdfFileEditor();

            // Insert pages 2‑5 from source.pdf into target.pdf at page 108.
            // Correct overload: Insert(string inputFile, int insertLocation, string sourceFile,
            //                         int startPage, int endPage, string outputFile)
            bool success = editor.Insert(targetPath, insertAtPage, sourcePath, startPage, endPage, outputPath);

            if (success)
            {
                Console.WriteLine($"Inserted pages {startPage}-{endPage} from '{sourcePath}' into '{targetPath}' at page {insertAtPage}. Saved as '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Page insertion reported failure.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
