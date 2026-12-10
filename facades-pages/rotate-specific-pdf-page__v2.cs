// Rotate Specific PDF Page Using PdfPageEditor
//
// Shows how to load a PDF, rotate page 3 by 90 degrees with PdfPageEditor, and save the modified
// document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "rotated3.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable, so we instantiate it directly.
        var editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Specify the page(s) to affect (1‑based indexing).
        editor.ProcessPages = new int[] { 3 };
        // Rotation is an integer representing degrees clockwise (0, 90, 180, 270).
        editor.Rotation = 90;

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Page 3 rotated and saved to '{outputPath}'.");
    }
}
