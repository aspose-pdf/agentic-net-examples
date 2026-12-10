// Shift Page Origin Using PdfPageEditor
//
// Shows how to load a PDF with PdfPageEditor, shift the origin of a specific page by a given
// offset, and save the modified document.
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
        const string outputPath = "output_shifted.pdf";

        // Verify the source PDF exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Error: File not found – {inputPath}");
            return;
        }

        // PdfPageEditor does NOT implement IDisposable, so do NOT use a using block
        var editor = new PdfPageEditor();

        // Load the PDF document
        editor.BindPdf(inputPath);

        // Shift the origin of page 6 by (30, 40) points
        // Page numbers are 1‑based in Aspose.Pdf
        int pageNumber = 6;
        float offsetX = 30f;
        float offsetY = 40f;

        // Choose the page(s) to affect
        editor.ProcessPages = new[] { pageNumber };
        // MovePosition takes only the X and Y offsets (float)
        editor.MovePosition(offsetX, offsetY);

        // Save the modified PDF
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Page {pageNumber} origin shifted and saved to '{outputPath}'.");
    }
}
