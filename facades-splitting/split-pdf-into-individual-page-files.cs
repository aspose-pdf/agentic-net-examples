// Split PDF into Individual Page Files
//
// Demonstrates how to split a source PDF into separate one‑page PDF files using Aspose.Pdf's
// PdfFileEditor.SplitToPages method.
//
// Aspose.PDF for .NET 26.11.0 example (Facades splitting), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf  = "input.pdf";
        const string outputDir = "SplitPages";

        // Verify the source PDF exists
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Source file not found: {inputPdf}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        try
        {
            // PdfFileEditor does NOT implement IDisposable – do NOT wrap in using
            PdfFileEditor editor = new PdfFileEditor();

            // Split each page of the source PDF into a separate PDF file.
            // Files will be named "outputDir\page_1.pdf", "outputDir\page_2.pdf", etc.
            editor.SplitToPages(inputPdf, outputDir);

            Console.WriteLine($"PDF split into individual pages under '{outputDir}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during split operation: {ex.Message}");
        }
    }
}