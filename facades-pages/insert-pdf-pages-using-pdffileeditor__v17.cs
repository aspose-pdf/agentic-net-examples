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

        // PdfFileEditor does NOT implement IDisposable, so no using block is required.
        var editor = new PdfFileEditor();

        // Insert pages 2‑4 from source.pdf into target.pdf at page 9 and save as merged.pdf.
        // Signature: Insert(string inputFile, int insertLocation, string sourceFile, int[] pageNumbers, string outputFile)
        editor.Insert(targetPath, 9, sourcePath, new[] { 2, 3, 4 }, outputPath);

        Console.WriteLine($"Inserted pages 2‑4 from '{sourcePath}' into '{targetPath}' at page 9. Result saved as '{outputPath}'.");
    }
}
