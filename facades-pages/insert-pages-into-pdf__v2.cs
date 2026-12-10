// Insert Pages from One PDF into Another
//
// Demonstrates how to insert pages 3‑5 from a source PDF into a target PDF at page 9 using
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
        const string sourcePath = "source.pdf";
        const string targetPath = "target.pdf";
        const string resultPath = "result.pdf";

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

        // Copy the original target PDF to a new file so the original remains unchanged
        File.Copy(targetPath, resultPath, true);

        // Pages to take from the source PDF (3, 4, 5)
        int[] pagesToInsert = new int[] { 3, 4, 5 };
        // Position in the target PDF where the pages will be inserted (before page 9)
        int insertAtPage = 9;

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block is needed
            var editor = new PdfFileEditor();

            // Correct overload signature:
            // Insert(string inputFile, int insertLocation, string sourceFile, int[] pageNumbers, string outputFile)
            // inputFile   -> the PDF we are inserting into (the copied target)
            // insertLocation -> 1‑based page number where insertion starts
            // sourceFile  -> PDF that provides the pages
            // pageNumbers -> array of source pages to insert
            // outputFile  -> where the merged PDF will be saved (can be the same as inputFile)
            bool ok = editor.Insert(resultPath, insertAtPage, sourcePath, pagesToInsert, resultPath);

            if (ok)
                Console.WriteLine($"Inserted pages {string.Join(",", pagesToInsert)} from '{sourcePath}' into '{resultPath}' at page {insertAtPage}.");
            else
                Console.Error.WriteLine("Insertion failed (Insert returned false).");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
