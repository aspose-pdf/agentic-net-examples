// Insert Pages from One PDF into Another
//
// Shows how to insert specific pages (3‑5) from a source PDF into a target PDF at page 54 using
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
        const string outputPath = "merged.pdf";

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

        // Copy the target PDF to the output file so the original remains unchanged
        File.Copy(targetPath, outputPath, true);

        // Pages to insert from the source PDF (1‑based indexing)
        int[] pagesToInsert = new int[] { 3, 4, 5 };

        // Insert the specified pages from source.pdf into merged.pdf at page 54
        // Correct overload: Insert(string targetFile, int insertLocation, string sourceFile, int[] sourcePages, string outputFile)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Insert(targetPath, 54, sourcePath, pagesToInsert, outputPath);

        Console.WriteLine($"Inserted pages {string.Join(",", pagesToInsert)} from '{sourcePath}' into '{outputPath}' at position 54.");
    }
}
