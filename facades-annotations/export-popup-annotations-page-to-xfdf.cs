// Export Popup Annotations from a Specific PDF Page to XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor and export only popup annotations from page 6
// into an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "policy_update.pdf";
        const string xfdfPath = "popupPage6.xfdf";
        const int pageNum = 6;

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        try
        {
            // PdfAnnotationEditor implements IDisposable – wrap in using
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                // Bind the source PDF
                editor.BindPdf(pdfPath);

                // Export only popup annotations from the specified page to XFDF
                // Use the overload that accepts (Stream, int startPage, int endPage, string[] annotationTypes)
                // Annotation type names are passed as strings, e.g., "Popup".
                using (FileStream fs = File.Create(xfdfPath))
                {
                    string[] annotTypes = new[] { "Popup" };
                    editor.ExportAnnotationsXfdf(fs, pageNum, pageNum, annotTypes);
                }
            }

            Console.WriteLine($"Popup annotations from page {pageNum} exported to '{xfdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
