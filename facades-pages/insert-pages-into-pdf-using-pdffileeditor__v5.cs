// Insert Pages from One PDF into Another Using PdfFileEditor
//
// Demonstrates how to insert pages 3‑8 from a source PDF into a target PDF at a specific position
// and save the result as a new file using Aspose.Pdf.Facades.PdfFileEditor.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "merged.pdf";

        // Verify that the source and target files exist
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

        // Copy the original target PDF to the output file.
        // This preserves the original file and allows us to modify the copy.
        File.Copy(targetPath, outputPath, true);

        // PdfFileEditor does NOT implement IDisposable, so no using block is needed.
        var editor = new PdfFileEditor();

        // Insert pages 3‑8 from source.pdf into the copied target (merged.pdf) at page 84.
        // The Insert overload signature is:
        //   Insert(string inputFile, int insertLocation, string sourceFile, int startPage, int endPage, string outputFile)
        // The target document comes first, then the 1‑based insert position, then the source document and page range, then the output file.
        bool success = editor.Insert(outputPath, 84, sourcePath, 3, 8, outputPath);

        if (success)
            Console.WriteLine($"Inserted pages 3‑8 from '{sourcePath}' into '{outputPath}' at page 84.");
        else
            Console.Error.WriteLine("Failed to insert pages.");
    }
}
