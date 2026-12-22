// Export Link Annotations from PDF Page to XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor and export only link annotations from a specific
// page to an XFDF file using ExportAnnotationsXfdf.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath   = "guide.pdf";
        const string xfdfPath  = "links.xfdf";
        const int    pageIndex = 2; // Aspose.Pdf uses 1‑based page indexing

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfAnnotationEditor does not implement IDisposable, instantiate directly.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        try
        {
            // Bind the source PDF to the editor.
            editor.BindPdf(pdfPath);

            // Export only link annotations from the specified page to an XFDF file.
            // ExportAnnotationsXfdf overload requires a stream, start page, end page and an array of annotation type names.
            int startPage = pageIndex;
            int endPage   = pageIndex;
            string[] annotTypes = new[] { "Link" }; // annotation type name for link annotations

            using (FileStream xfdfStream = File.Create(xfdfPath))
            {
                editor.ExportAnnotationsXfdf(xfdfStream, startPage, endPage, annotTypes);
            }

            Console.WriteLine($"Link annotations from page {pageIndex} exported to '{xfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // If the editor ever implements IDisposable in future versions, release it safely.
            if (editor is IDisposable disposable) disposable.Dispose();
        }
    }
}
