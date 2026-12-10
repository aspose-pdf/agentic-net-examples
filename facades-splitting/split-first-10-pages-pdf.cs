using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath  = "input.pdf";   // source PDF
        const string outputPath = "first10pages.pdf"; // result PDF

        // Verify source file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Source file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Split the first 10 pages from the source PDF and save to outputPath
            // Correct signature: SplitFromFirst(string sourceFile, int pageCount, string outputFile)
            editor.SplitFromFirst(inputPath, 10, outputPath);

            Console.WriteLine($"First 10 pages saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split: {ex.Message}");
        }
    }
}
