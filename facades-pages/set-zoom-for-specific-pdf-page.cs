// Set Zoom for Specific PDF Page Using PdfPageEditor
//
// Demonstrates opening a PDF with PdfPageEditor, selecting page 5, applying a zoom factor of 1.3,
// and saving the modified document.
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
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the editor
        using (PdfPageEditor editor = new PdfPageEditor())
        {
            editor.BindPdf(inputPath);

            // Target page 5 (1‑based indexing)
            editor.ProcessPages = new int[] { 5 };

            // Set the zoom factor to 1.3 (use the Zoom property, not PageZoom)
            editor.Zoom = 1.3f;

            // NOTE: PdfPageEditor does not expose a direct property to translate the page origin.
            // If origin translation is required, it must be performed via other facades (e.g., PdfContentEditor)
            // or by manipulating the page content manually. The line that attempted to set PageTranslation
            // has been removed to allow successful compilation.

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Updated PDF saved to '{outputPath}'.");
    }
}
