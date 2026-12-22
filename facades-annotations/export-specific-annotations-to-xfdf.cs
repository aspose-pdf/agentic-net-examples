// Export Selected Annotations from PDF to XFDF
//
// Demonstrates how to bind a PDF file, select specific annotation types, and export those
// annotations from pages 1‑10 to an XFDF file using Aspose.Pdf.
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
        const string pdfPath = "contract_final.pdf";
        const string xfdfPath = "contractAll.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Annotation types to export (any three supported types)
        AnnotationType[] types = new AnnotationType[]
        {
            AnnotationType.Text,
            AnnotationType.Highlight,
            AnnotationType.Stamp
        };

        // PdfAnnotationEditor implements IDisposable – wrap in using
        using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
        {
            // Bind the source PDF document
            editor.BindPdf(pdfPath);

            // Export the selected annotations from pages 1‑10 to XFDF
            using (FileStream xfdfStream = File.Create(xfdfPath))
            {
                // ExportAnnotationsXfdf(stream, startPage, endPage, AnnotationType[])
                editor.ExportAnnotationsXfdf(xfdfStream, 1, 10, types);
            }
        }

        Console.WriteLine($"Annotations exported to '{xfdfPath}'.");
    }
}
