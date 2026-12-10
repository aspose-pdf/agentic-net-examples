// Set Zoom on Specific PDF Page using PdfPageEditor
//
// Shows how to load a PDF with PdfPageEditor, apply a 0.75 zoom factor to page 4, and save the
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
        const string outputPath = "output_zoomed.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor implements IDisposable, so wrap it in a using block.
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the source PDF.
            editor.BindPdf(inputPath);

            // Specify the page(s) to affect (1‑based indexing).
            editor.ProcessPages = new int[] { 4 };

            // Apply the zoom factor.
            editor.Zoom = 0.75f;

            // Save the modified PDF to a new file.
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page 4 zoom set to 0.75 and saved as '{outputPath}'.");
    }
}
