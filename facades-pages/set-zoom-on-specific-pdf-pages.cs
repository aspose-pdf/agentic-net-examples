using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Pages on which the zoom factor will be set (1‑based indexing)
        int[] targetPages = { 4, 8, 12, 16, 20, 24, 28, 32 };
        float zoomFactor = 1.3f;

        // Use PdfPageEditor with ProcessPages and Zoom properties
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);
            editor.ProcessPages = targetPages;   // specify pages to affect
            editor.Zoom = zoomFactor;            // apply zoom
            editor.Save(outputPath);
        }

        Console.WriteLine($"Zoom factor {zoomFactor} applied to pages and saved as '{outputPath}'.");
    }
}
