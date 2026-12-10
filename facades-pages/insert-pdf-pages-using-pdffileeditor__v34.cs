// Insert PDF Pages Using PdfFileEditor
//
// Shows how to insert pages 2‑5 from a source PDF into a target PDF at a specific page using
// Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades; // PdfFileEditor resides here

class Program
{
    static void Main()
    {
        const string sourcePath   = "source.pdf";   // PDF containing pages 2‑5 to insert
        const string targetPath   = "target.pdf";   // PDF into which pages will be inserted
        const string resultPath   = "result.pdf";   // Output PDF after insertion
        const int   insertAtPage = 15;              // Insert before this page (1‑based index)

        // Verify that source and target files exist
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
            // Create the PdfFileEditor instance (it does NOT implement IDisposable)
            var editor = new PdfFileEditor();

            // Define the page numbers to take from the source PDF (2‑5 inclusive)
            int[] pagesToInsert = new[] { 2, 3, 4, 5 };

            // Insert the selected pages into the target PDF at the specified position
            // Signature: Insert(string inputFile, int insertLocation, string sourceFile, int[] pageNumbers, string outputFile)
            editor.Insert(targetPath, insertAtPage, sourcePath, pagesToInsert, resultPath);

            Console.WriteLine($"Pages 2‑5 from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}.");
            Console.WriteLine($"Result saved as '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
