// Apply Zoom to Specific PDF Page Using PdfPageEditor
//
// Shows how to load a PDF with PdfPageEditor, select page 9, apply a 0.9 zoom factor, and save the
// transformed document while using a using block for deterministic disposal.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfPageEditor implements IDisposable; ensure deterministic disposal
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            // Load the source PDF
            editor.BindPdf(inputPath);

            // Specify the page(s) to edit – 1‑based indexing
            editor.ProcessPages = new int[] { 9 };

            // NOTE: In recent Aspose.Pdf versions the PageShift property has been removed.
            // If you need to move the page content, you must use other facades (e.g., PdfContentEditor)
            // or manipulate the page's transformation matrix directly. For the purpose of this
            // example we only apply the zoom factor.

            // Apply a zoom factor of 0.9 (90% of original size)
            editor.Zoom = 0.9f;

            // Save the transformed PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Page 9 transformed and saved to '{outputPath}'.");
    }
}
