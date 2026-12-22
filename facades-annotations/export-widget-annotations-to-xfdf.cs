// Export Widget Annotations to XFDF from Specific Pages
//
// Shows how to bind a PDF with PdfAnnotationEditor and export widget annotations from pages 10‑15
// to an XFDF file using ExportAnnotationsXfdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "catalog.pdf";
        const string xfdfPath = "widgets.xfdf";
        const int startPage = 10;
        const int endPage = 15;

        // Verify input PDF exists
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        // PdfAnnotationEditor does NOT implement IDisposable, so no using block is required.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();
        editor.BindPdf(pdfPath);

        // Annotation type names to export – widget annotations are identified by the string "Widget"
        string[] annotationTypes = new[] { "Widget" };

        // Export widget annotations from the specified page range to XFDF.
        using (FileStream xfdfStream = File.Create(xfdfPath))
        {
            // Overload: ExportAnnotationsXfdf(Stream output, int startPage, int endPage, string[] annotationTypes)
            editor.ExportAnnotationsXfdf(xfdfStream, startPage, endPage, annotationTypes);
        }

        Console.WriteLine($"Widget annotations from pages {startPage}-{endPage} exported to '{xfdfPath}'.");
    }
}
