// Delete Specific Pages from PDF
//
// Shows how to remove non‑contiguous pages (3, 6, and 9) from a PDF file using
// Aspose.Pdf.Facades.PdfFileEditor.Delete.
//
// Aspose.PDF for .NET 26.12.0 example (Facades documents), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";
        const string outputPath = "output.pdf";

        // Verify the source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block
            PdfFileEditor editor = new PdfFileEditor();

            // Pages are 1‑based; specify the pages to delete
            int[] pagesToDelete = new int[] { 3, 6, 9 };

            // Delete the specified pages and write the result to a new file
            // Correct overload: Delete(string inputPath, int[] pages, string outputPath)
            editor.Delete(inputPath, pagesToDelete, outputPath);

            Console.WriteLine($"Pages 3, 6, and 9 deleted. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
