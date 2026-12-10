// Scale a Specific PDF Page Using PdfPageEditor
//
// Demonstrates loading a PDF with PdfPageEditor, applying a 0.5 zoom factor to page 5, and saving
// the scaled PDF.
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
        const string outputPath = "scaled_page5.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor does NOT implement IDisposable, so no using block is required.
        var editor = new PdfPageEditor();
        editor.BindPdf(inputPath);

        // Specify the page(s) to affect via the ProcessPages property (1‑based indexing).
        editor.ProcessPages = new[] { 5 };

        // Apply a zoom factor of 0.5 (50%). Use the Zoom property; SetPageZoom no longer exists.
        editor.Zoom = 0.5f;

        // Save the modified PDF.
        editor.Save(outputPath);

        Console.WriteLine($"Page 5 scaled by 0.5 and saved to '{outputPath}'.");
    }
}
