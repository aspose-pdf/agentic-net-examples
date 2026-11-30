using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "resized.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable
        PdfPageEditor editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Process pages 2 through 4 (inclusive)
        editor.ProcessPages = new int[] { 2, 3, 4 };

        // Set the target page size to Letter (8.5" x 11" = 612 x 792 points)
        editor.PageSize = new PageSize(612, 792);

        // Save the resized PDF
        editor.Save(outputPath);

        Console.WriteLine($"Resized PDF saved to '{outputPath}'.");
    }
}
