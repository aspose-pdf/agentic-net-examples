// Center Align PDF Page Using PdfPageEditor
//
// Demonstrates how to set the horizontal alignment of page 10 to Center using
// Aspose.Pdf.Facades.PdfPageEditor and save the updated PDF.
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
        const string outputPath = "output_centered.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        try
        {
            // PdfPageEditor does not implement IDisposable in older versions, so we instantiate it directly.
            PdfPageEditor editor = new PdfPageEditor();

            // Load the PDF file.
            editor.BindPdf(inputPath);

            // Specify the page(s) to be processed – 1‑based indexing.
            editor.ProcessPages = new int[] { 10 };

            // Apply horizontal alignment.
            editor.HorizontalAlignment = HorizontalAlignment.Center;

            // Save the modified PDF.
            editor.Save(outputPath);

            Console.WriteLine($"Page 10 horizontal alignment set to Center and saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
