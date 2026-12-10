using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "extracted_pages.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Aspose.Pdf uses 1‑based page numbers
        int[] pagesToExtract = new int[] { 5, 7, 9 };

        // PdfFileEditor does not implement IDisposable, so no using block
        PdfFileEditor editor = new PdfFileEditor();

        try
        {
            // Correct argument order: source file, pages array, destination file
            editor.Extract(inputPath, pagesToExtract, outputPath);
            Console.WriteLine($"Pages {string.Join(", ", pagesToExtract)} saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Extraction failed: {ex.Message}");
        }
    }
}
