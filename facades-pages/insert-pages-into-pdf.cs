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

        // Verify that the input files exist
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

        // PdfFileEditor provides a static‑style Insert overload that works with file paths.
        // Signature: Insert(string inputFile, int insertLocation, string portFile,
        //                  int startPage, int endPage, string outputFile)
        // Page numbers are 1‑based.
        var editor = new PdfFileEditor();
        editor.Insert(targetPath, 8, sourcePath, 2, 5, outputPath);

        Console.WriteLine($"Inserted pages 2‑5 from '{sourcePath}' into '{targetPath}' at page 8. Output saved as '{outputPath}'.");
    }
}
