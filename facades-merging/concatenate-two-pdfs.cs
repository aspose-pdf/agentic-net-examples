// Merge Two PDFs Using PdfFileEditor
//
// Demonstrates how to concatenate two PDF files into a single merged PDF using Aspose.Pdf's
// PdfFileEditor class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";
        const string outputPdf = "merged.pdf";

        // Verify input files exist
        if (!File.Exists(firstPdf))
        {
            Console.Error.WriteLine($"File not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"File not found: {secondPdf}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable; do NOT use a using block
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two PDFs and write the result to outputPdf
            editor.Concatenate(firstPdf, secondPdf, outputPdf);

            Console.WriteLine($"Merged PDF saved to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during concatenation: {ex.Message}");
        }
    }
}