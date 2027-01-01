// Merge PDFs without Outlines using PdfFileEditor
//
// Demonstrates how to concatenate two PDF files while disabling the copying of outlines (bookmarks)
// using Aspose.Pdf's PdfFileEditor class.
//
// Aspose.PDF for .NET 26.12.0 example (Facades merging), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input PDF file paths
        const string firstPdf  = "first.pdf";
        const string secondPdf = "second.pdf";

        // Output PDF file path
        const string outputPdf = "merged.pdf";

        // Verify that both source files exist
        if (!File.Exists(firstPdf) || !File.Exists(secondPdf))
        {
            Console.Error.WriteLine("One or both input PDF files were not found.");
            return;
        }

        // PdfFileEditor does NOT implement IDisposable, so we instantiate it directly
        PdfFileEditor editor = new PdfFileEditor();

        // Disable copying of outlines (bookmarks) from the source PDFs
        editor.CopyOutlines = false;

        // Concatenate the two PDFs and save the result to the output path
        editor.Concatenate(firstPdf, secondPdf, outputPdf);

        Console.WriteLine($"Successfully concatenated PDFs to '{outputPdf}' with outlines disabled.");
    }
}