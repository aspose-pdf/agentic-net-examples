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

        // Insert pages 5‑9 from source.pdf into target.pdf at page 62
        const int insertPosition = 62; // 1‑based page index where insertion occurs
        const int startPage = 5;
        const int endPage   = 9;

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

        try
        {
            // PdfFileEditor does NOT implement IDisposable; instantiate directly
            PdfFileEditor editor = new PdfFileEditor();

            // Use the six‑parameter Insert overload:
            // Insert(string inputFile, int insertLocation, string portFile,
            //        int startPage, int endPage, string outputFile)
            editor.Insert(targetPath, insertPosition, sourcePath, startPage, endPage, outputPath);

            Console.WriteLine($"Pages {startPage}-{endPage} from '{sourcePath}' inserted into '{targetPath}' at position {insertPosition}.");
            Console.WriteLine($"Result saved as '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}