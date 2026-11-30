using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "repositioned.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor implements IDisposable, so wrap it in a using block.
        using (var editor = new PdfPageEditor())
        {
            // Load the source PDF.
            editor.BindPdf(inputPath);

            // Choose the pages to affect (1‑based indices).
            editor.ProcessPages = new[] { 1, 2, 3 };

            // Shift the origin of the selected pages by (10,10) points.
            editor.MovePosition(10f, 10f);

            // Save the modified PDF.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Repositioned PDF saved to '{outputPath}'.");
    }
}
