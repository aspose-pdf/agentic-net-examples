// Zoom Specific PDF Page Using PdfPageEditor
//
// Shows how to open a PDF with PdfPageEditor, apply a 150% zoom to page 3, and save the modified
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
        const string outputPath = "output_zoomed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable, so we instantiate it directly.
        var pageEditor = new PdfPageEditor();
        pageEditor.BindPdf(inputPath);

        // Specify the target page(s) using the ProcessPages property (1‑based indexing).
        pageEditor.ProcessPages = new int[] { 3 }; // page 3
        pageEditor.Zoom = 1.5f;                    // 150% zoom

        // Save the modified PDF.
        pageEditor.Save(outputPath);

        Console.WriteLine($"Saved zoomed PDF to '{outputPath}'.");
    }
}
