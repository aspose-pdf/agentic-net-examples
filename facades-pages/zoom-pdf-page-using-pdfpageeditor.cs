// Zoom Specific PDF Page Using PdfPageEditor
//
// Shows how to open a PDF with PdfPageEditor, apply a 2.0 zoom factor to page 2, and save the
// modified document.
//
// Aspose.PDF for .NET 26.11.0 example (Facades pages), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "zoomed_page2.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does not implement IDisposable in older versions, so a simple instance is sufficient.
        var editor = new PdfPageEditor();
        editor.BindPdf(inputPath);
        // Specify the page(s) to affect using the ProcessPages property (1‑based indexing).
        editor.ProcessPages = new int[] { 2 };
        // Apply a zoom (scale) factor. The property expects a float.
        editor.Zoom = 2.0f;
        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Zoomed PDF saved to '{outputPath}'.");
    }
}
