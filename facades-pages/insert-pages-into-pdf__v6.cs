using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string targetPath = "target.pdf";
        const string sourcePath = "source.pdf";
        const string outputPath = "updated.pdf";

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

        // PdfFileEditor does NOT implement IDisposable, so no using block
        PdfFileEditor editor = new PdfFileEditor();

        // Insert pages 3‑6 from source.pdf into target.pdf at page position 2
        // Overload: Insert(string inputFile, int insertLocation,
        //                  string portFile, int startPage, int endPage,
        //                  string outputFile)
        editor.Insert(targetPath, 2, sourcePath, 3, 6, outputPath);

        Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
    }
}