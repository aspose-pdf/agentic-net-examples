// Export Specific Annotation Types from PDF to XFDF
//
// Shows how to bind a PDF, select pages 3‑7, filter for Text and Highlight annotations, and export
// those annotations to an XFDF file using PdfAnnotationEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // for AnnotationType enum

class Program
{
    static void Main()
    {
        const string pdfPath = "policy.pdf";
        const string xfdfPath = "types.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Pages 3 through 7 (inclusive)
        int startPage = 3;
        int endPage   = 7;

        // Desired annotation types – Text and Highlight
        AnnotationType[] desiredTypes = new AnnotationType[]
        {
            AnnotationType.Text,
            AnnotationType.Highlight
        };

        try
        {
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                // Bind the source PDF document
                editor.BindPdf(pdfPath);

                // Export only the selected annotation types from the page range to XFDF.
                // The correct method name is ExportAnnotationsXfdf (note the trailing "Xfdf").
                using (FileStream xfdfStream = File.Create(xfdfPath))
                {
                    editor.ExportAnnotationsXfdf(xfdfStream, startPage, endPage, desiredTypes);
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
