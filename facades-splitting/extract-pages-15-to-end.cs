using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string sourcePath = "input.pdf";
        const string outputPath = "pages_15_to_end.pdf";

        // Verify the source PDF exists.
        if (!File.Exists(sourcePath))
        {
            Console.Error.WriteLine($"Source file not found: {sourcePath}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so do NOT wrap it in a using block.
            PdfFileEditor editor = new PdfFileEditor();

            // SplitToEnd extracts pages from the specified start page (1‑based) to the end of the document.
            // Here we start at page 15.
            editor.SplitToEnd(sourcePath, 15, outputPath);

            Console.WriteLine($"Pages 15‑end saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split: {ex.Message}");
        }
    }
}