// Extract Specific Pages from PDF Stream
//
// Demonstrates how to use Aspose.Pdf.Facades.PdfFileEditor to extract pages 25, 30, and 35 from a
// PDF source and save them to a new PDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Path to the source PDF file (could be any stream source)
        const string sourcePath = "input.pdf";
        // Path for the resulting PDF containing only the selected pages
        const string outputPath = "selected_stream.pdf";

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so it is NOT wrapped in a using block
        PdfFileEditor editor = new PdfFileEditor();

        // Define the pages to extract (1‑based indexing)
        int[] pagesToExtract = new int[] { 25, 30, 35 };

        // Extract the specified pages from the source file into the destination file.
        // NOTE: The correct overload signature is Extract(string sourceFile, int[] pages, string destFile).
        editor.Extract(sourcePath, pagesToExtract, outputPath);

        Console.WriteLine($"Pages 25, 30, 35 have been extracted to '{outputPath}'.");
    }
}
