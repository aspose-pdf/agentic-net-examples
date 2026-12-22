// Import XFDF Annotations into PDF and Save Merged Document
//
// Demonstrates how to bind a PDF, import annotations from an XFDF file using PdfAnnotationEditor,
// and save the resulting merged PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath      = "contract.pdf";
        const string xfdfPath     = "contract.xfdf";
        const string outputPath   = "MergedContract.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF file not found: {xfdfPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor does not implement IDisposable, so no using block is needed.
            PdfAnnotationEditor editor = new PdfAnnotationEditor();

            // Bind the source PDF.
            editor.BindPdf(pdfPath);

            // Import annotations from the XFDF file.
            editor.ImportAnnotationFromXfdf(xfdfPath);

            // Save the merged document with annotations.
            editor.Save(outputPath);

            Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}