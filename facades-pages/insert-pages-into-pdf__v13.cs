// Insert Pages from One PDF into Another
//
// Shows how to use Aspose.Pdf.Facades.PdfFileEditor to insert pages 6‑9 from a source PDF into a
// target PDF at page 52 and save the result as a new file.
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
        const string outputPath = "final.pdf";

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

        // Insert pages 6‑9 from source.pdf into target.pdf at page 52 and save as final.pdf
        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT use a using block
            var editor = new PdfFileEditor();

            // Correct overload: Insert(string inputFile, int insertLocation,
            //                         string sourceFile, int startPage, int endPage,
            //                         string outputFile)
            // The target (inputFile) comes first, then the 1‑based insert position,
            // then the source file and the page range to copy, finally the output file.
            bool success = editor.Insert(targetPath, 52, sourcePath, 6, 9, outputPath);

            if (success)
                Console.WriteLine($"Inserted pages 6‑9 from '{sourcePath}' into '{outputPath}' at page 52.");
            else
                Console.Error.WriteLine("Page insertion reported failure.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during page insertion: {ex.Message}");
        }
    }
}
