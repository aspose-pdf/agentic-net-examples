// Insert Pages from Source PDF into Target PDF
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 3‑7 from a source PDF into a
// target PDF at page 42 and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input and output file paths
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "final.pdf";

        // Verify that source and target files exist
        if (!File.Exists(targetPath))
        {
            Console.Error.WriteLine($"Target file not found: {targetPath}");
            return;
        }

        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        // Page numbers (1‑based indexing)
        int insertAtPage = 42; // Insert before page 42 of the target
        int sourceStart  = 3;  // First page to take from source.pdf
        int sourceEnd    = 7;  // Last page to take from source.pdf

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT wrap in using
            var editor = new PdfFileEditor();

            // Insert pages 3‑7 from source.pdf into target.pdf at position 42
            // The Insert overload signature is:
            //   Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
            // It returns a bool indicating success.
            bool success = editor.Insert(targetPath, insertAtPage, sourcePath, sourceStart, sourceEnd, outputPath);

            if (success)
            {
                Console.WriteLine($"Pages {sourceStart}-{sourceEnd} from '{sourcePath}' inserted into '{targetPath}' at page {insertAtPage}.");
                Console.WriteLine($"Result saved as '{outputPath}'.");
            }
            else
            {
                Console.Error.WriteLine("Page insertion failed.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
