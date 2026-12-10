// Insert Pages into PDF at Specific Position
//
// Demonstrates how to insert selected pages from one PDF into another PDF at a given page number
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
        const string sourcePath = "source.pdf";   // PDF containing pages to insert
        const string targetPath = "target.pdf";   // PDF into which pages will be inserted
        const string resultPath = "result.pdf";   // Output PDF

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

        // Prepare the result file (a copy of the target) because PdfFileEditor works in‑place
        try
        {
            File.Copy(targetPath, resultPath, true);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to create result file: {ex.Message}");
            return;
        }

        // Pages 1‑5 from the source PDF
        int[] pagesToInsert = new int[] { 1, 2, 3, 4, 5 };

        // Insert after page 60 (i.e., before page 61)
        int insertAtPage = 60;

        // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
        var editor = new PdfFileEditor();

        try
        {
            // Correct overload: Insert(target, insertLocation, source, pageNumbers, output)
            bool success = editor.Insert(targetPath, insertAtPage, sourcePath, pagesToInsert, resultPath);
            if (success)
                Console.WriteLine($"Pages 1‑5 from '{sourcePath}' inserted into '{resultPath}' at position {insertAtPage}.");
            else
                Console.Error.WriteLine("Insertion reported failure.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
