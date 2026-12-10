// Insert Pages from One PDF into Another
//
// Shows how to insert pages 1‑3 from a source PDF into a target PDF at page 54 using
// Aspose.Pdf.Facades.PdfFileEditor and save the merged document.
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
        const string outputPath = "merged.pdf";

        // Verify input files exist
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

        // Preserve the original target PDF by copying it to the output location first
        File.Copy(targetPath, outputPath, true);

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Pages are 1‑based in Aspose.Pdf. Insert pages 1‑3 from source.pdf
        // into the copied target (outputPath) starting at page 54.
        int[] pagesToInsert = new int[] { 1, 2, 3 };
        // Correct overload: Insert(target, insertLocation, source, pageNumbers, output)
        editor.Insert(targetPath, 54, sourcePath, pagesToInsert, outputPath);

        Console.WriteLine($"Inserted pages 1‑3 from '{sourcePath}' into '{targetPath}' at page 54. Result saved as '{outputPath}'.");
    }
}
