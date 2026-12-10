// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 1‑2 from a source PDF into a
// target PDF at page 96 and save the combined document.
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
        const string outputPath = "combined.pdf"; // Resulting PDF

        // Verify that input files exist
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

        // PdfFileEditor does NOT implement IDisposable – do NOT wrap in a using block
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 1‑2 from source.pdf into target.pdf after page 96
        // Correct overload: Insert(targetFile, insertAfterPage, sourceFile, startPage, endPage, outputFile)
        bool success = editor.Insert(targetPath, 96, sourcePath, 1, 2, outputPath);
        if (!success)
        {
            Console.Error.WriteLine("Failed to insert pages.");
            return;
        }

        Console.WriteLine($"Pages 1‑2 from '{sourcePath}' inserted into '{targetPath}' at position 96.");
        Console.WriteLine($"Combined PDF saved as '{outputPath}'.");
    }
}
