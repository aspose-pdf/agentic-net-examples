// Zoom Specific Pages of a PDF using PdfPageEditor
//
// Shows how to open a PDF, apply a 1.4 zoom factor to pages 2‑4 with PdfPageEditor, and save the
// modified document.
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
        const string outputPath = "zoomed_output.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does NOT implement IDisposable, so we instantiate it directly
        var editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Specify the pages to be zoomed (1‑based indexing)
        editor.ProcessPages = new[] { 2, 3, 4 };

        // Apply a zoom factor of 1.4 (140 %)
        editor.Zoom = 1.4f;

        // Save the modified PDF to a new file
        editor.Save(outputPath);

        Console.WriteLine($"Zoom applied and saved to '{outputPath}'.");
    }
}
