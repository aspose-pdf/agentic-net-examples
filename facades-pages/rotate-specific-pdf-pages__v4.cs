using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated_output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Rotate specific pages using PdfPageEditor.
        // PdfPageEditor does not expose a RotatePage method; instead set the
        // ProcessPages property to the pages you want to affect and assign the
        // Rotation property (allowed values: 0, 90, 180, 270).
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);

            // 1‑based page numbers to rotate.
            editor.ProcessPages = new int[] { 25, 27, 29 };

            // Rotate the selected pages 90 degrees clockwise.
            editor.Rotation = 90;

            editor.Save(outputPath);
        }

        Console.WriteLine($"Rotated pages saved to '{outputPath}'.");
    }
}
