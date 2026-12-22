// Export Stamp Annotations from a PDF Page to XFDF
//
// Demonstrates how to bind a PDF with PdfAnnotationEditor and export only stamp annotations from a
// specific page (page 7) to an XFDF file.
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
        const string pdfPath = "manual_v2.pdf";
        const string xfdfPath = "stampPage7.xfdf";
        const int pageNumber = 7;

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        // PdfAnnotationEditor implements IDisposable, so wrap it in a using block.
        using (var editor = new PdfAnnotationEditor())
        {
            // Bind the source PDF.
            editor.BindPdf(pdfPath);

            // Export only stamp annotations from page 7 to an XFDF file.
            using (FileStream xfdfStream = File.Create(xfdfPath))
            {
                editor.ExportAnnotationsXfdf(
                    xfdfStream,
                    pageNumber,          // start page
                    pageNumber,          // end page (same as start for a single page)
                    new[] { AnnotationType.Stamp } // annotation types to export
                );
            }
        }

        Console.WriteLine($"Stamp annotations from page {pageNumber} exported to '{xfdfPath}'.");
    }
}
