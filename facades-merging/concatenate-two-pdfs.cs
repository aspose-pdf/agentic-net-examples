// Concatenate Two PDFs into a Single Document
//
// Demonstrates how to merge two PDF files into one using Aspose.Pdf's PdfFileEditor.Concatenate
// method and save the result.
//
// Aspose.PDF for .NET 26.11.0 example (Facades merging), compile-tested before publishing.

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
            Console.Error.WriteLine($"Input file not found: {firstPdf}");
            return;
        }
        if (!File.Exists(secondPdf))
        {
            Console.Error.WriteLine($"Input file not found: {secondPdf}");
            return;
        }

        try
        {
            // PdfFileEditor does NOT implement IDisposable, so no using block is needed
            PdfFileEditor editor = new PdfFileEditor();

            // Concatenate the two PDFs and write the result to outputPdf
            editor.Concatenate(new[] { firstPdf, secondPdf }, outputPdf);

            Console.WriteLine($"PDF files merged successfully into '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during PDF concatenation: {ex.Message}");
        }
    }
}