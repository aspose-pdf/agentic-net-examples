using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "final.pdf";

        // Verify that the input files exist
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

        // Insert pages 2‑4 from source.pdf into target.pdf at page 52
        // InsertLocation is 1‑based; the overload used is:
        // Insert(string inputFile, int insertLocation, string portFile,
        //        int startPage, int endPage, string outputFile)
        PdfFileEditor editor = new PdfFileEditor();
        editor.Insert(targetPath, 52, sourcePath, 2, 4, outputPath);

        Console.WriteLine($"Pages inserted successfully. Result saved to '{outputPath}'.");
    }
}