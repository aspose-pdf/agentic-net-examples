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

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
            Aspose.Pdf.Facades.PdfFileEditor editor = new Aspose.Pdf.Facades.PdfFileEditor();

            // Insert pages 3‑8 from source.pdf into target.pdf after page 38
            // Signature: Insert(string inputFile, int insertLocation,
            //                  string portFile, int startPage, int endPage,
            //                  string outputFile)
            editor.Insert(targetPath, 38, sourcePath, 3, 8, outputPath);

            Console.WriteLine($"Pages inserted successfully. Output saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during insertion: {ex.Message}");
        }
    }
}