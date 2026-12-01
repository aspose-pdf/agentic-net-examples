using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "extracted_pages.pdf";
        const int startPage = 3;
        const int endPage = 8;

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // PdfFileEditor does not implement IDisposable, instantiate directly.
        var editor = new PdfFileEditor();

        // Correct overload: Extract(string inputFile, int startPage, int endPage, string outputFile)
        editor.Extract(inputPath, startPage, endPage, outputPath);

        Console.WriteLine($"Pages {startPage}-{endPage} extracted to '{outputPath}'.");
    }
}
