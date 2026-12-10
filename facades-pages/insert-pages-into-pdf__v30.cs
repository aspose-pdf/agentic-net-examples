// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 5‑7 from a source PDF into a
// target PDF at page 106 and save the combined document.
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
        const string outputPath = "combined.pdf";

        // Ensure the input files exist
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
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
            var editor = new PdfFileEditor();

            // Insert pages 5‑7 from source.pdf into target.pdf at page 106 and save as combined.pdf.
            // Correct overload signature (Aspose.PDF 26.x):
            //   Insert(string targetFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
            // insertLocation is 1‑based page number in the target where the first page will be inserted.
            bool success = editor.Insert(targetPath, 106, sourcePath, 5, 7, outputPath);

            if (success)
                Console.WriteLine($"Inserted pages 5‑7 from '{sourcePath}' into '{targetPath}' at page 106. Saved as '{outputPath}'.");
            else
                Console.Error.WriteLine("Page insertion reported failure.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
