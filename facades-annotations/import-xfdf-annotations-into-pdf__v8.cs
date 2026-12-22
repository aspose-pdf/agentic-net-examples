// Import XFDF Annotations into PDF using PdfAnnotationEditor
//
// Shows how to bind a PDF, import annotations from an XFDF file with PdfAnnotationEditor, and save
// the updated document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string xfdfPath = "annotations.xfdf";
        const string outputPdfPath = "output.pdf";

        // Verify input files exist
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
            // PdfAnnotationEditor provides XFDF import functionality.
            var editor = new PdfAnnotationEditor();
            editor.BindPdf(pdfPath);
            // Correct method name for importing XFDF annotations.
            editor.ImportAnnotationsFromXfdf(xfdfPath);
            editor.Save(outputPdfPath);
            editor.Close();

            Console.WriteLine($"Annotations imported and saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
