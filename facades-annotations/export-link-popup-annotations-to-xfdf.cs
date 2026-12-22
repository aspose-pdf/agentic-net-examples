// Export Link and Popup Annotations from a PDF Page to XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor and export only Link and Popup annotations from
// a specific page into an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "policy_v1.pdf";
        const string xfdfPath = "linksPopups.xfdf";
        const int pageNumber = 5; // page to export annotations from

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"Input PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor implements IDisposable – wrap in using for deterministic cleanup
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                // Bind the source PDF document
                editor.BindPdf(pdfPath);

                // Export only Link and Popup annotations from the specified page to XFDF.
                // ExportAnnotationsXfdf writes XFDF to a stream; we provide the page range (single page)
                // and the desired annotation types.
                using (FileStream xfdfStream = File.Create(xfdfPath))
                {
                    editor.ExportAnnotationsXfdf(
                        xfdfStream,
                        pageNumber,          // start page
                        pageNumber,          // end page (same as start for a single page)
                        new[] { AnnotationType.Link, AnnotationType.Popup } // types to export
                    );
                }
            }

            Console.WriteLine($"Annotations exported to '{xfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
