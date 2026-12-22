// Import Multiple XFDF Annotations and Merge into PDF
//
// Demonstrates binding a PDF with PdfAnnotationEditor, importing annotations from several XFDF
// files in a single call, and saving the combined PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "handbook.pdf";
        string[] xfdfFiles = { "annotations1.xfdf", "annotations2.xfdf", "annotations3.xfdf" };
        const string outputPath = "MergedHandbook.pdf";

        // Verify the source PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // Verify each XFDF file exists
        foreach (var xfdf in xfdfFiles)
        {
            if (!File.Exists(xfdf))
            {
                Console.Error.WriteLine($"XFDF not found: {xfdf}");
                return;
            }
        }

        // PdfAnnotationEditor does not implement IDisposable, so no using block is required
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the PDF document to the editor
        editor.BindPdf(pdfPath);

        // Import annotations from all XFDF files in one call (ImportAnnotations expects a string[])
        editor.ImportAnnotations(xfdfFiles);

        // Save the merged PDF with all imported annotations
        editor.Save(outputPath);

        Console.WriteLine($"Merged PDF saved to '{outputPath}'.");
    }
}
