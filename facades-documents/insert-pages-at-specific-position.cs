// Insert Page from External PDF at Specific Position
//
// Demonstrates how to insert a page from another PDF file into a source PDF at a given page index
// using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "source.pdf";   // Original PDF
        const string insertPath = "insert.pdf";   // PDF containing the page(s) to insert
        const string outputPath = "output.pdf";   // Resulting PDF

        // Verify that the input files exist
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }
        if (!File.Exists(insertPath))
        {
            Console.Error.WriteLine($"Insert file not found: {insertPath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable; do NOT wrap it in a using block
        var editor = new PdfFileEditor();

        try
        {
            // Insert the first page of insertPath into sourcePath at position 5.
            // The overload requires startPage and endPage (both inclusive).
            // If insert.pdf contains only one page, use 1,1. For multiple pages adjust accordingly.
            bool success = editor.Insert(sourcePath, 5, insertPath, 1, 1, outputPath);
            Console.WriteLine(success
                ? $"Insertion completed. Output saved to '{outputPath}'."
                : "Insertion failed without throwing an exception.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}
