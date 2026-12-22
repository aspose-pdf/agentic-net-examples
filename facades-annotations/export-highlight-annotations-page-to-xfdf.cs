// Export Highlight Annotations from a Specific PDF Page to XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor and export only highlight annotations from a
// chosen page into an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "brochure2022.pdf";
        const string xfdfPath = "page4Highlight.xfdf";
        const int pageNumber = 4;

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Create the editor and bind the PDF.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();
        editor.BindPdf(pdfPath);

        // Export only Highlight annotations from the specified page.
        string[] annotTypes = new[] { "Highlight" };
        using (FileStream xfdfStream = File.Create(xfdfPath))
        {
            // ExportAnnotationsXfdf(FileStream, startPage, endPage, string[] annotationTypes)
            editor.ExportAnnotationsXfdf(xfdfStream, pageNumber, pageNumber, annotTypes);
        }

        Console.WriteLine($"Highlight annotations from page {pageNumber} exported to '{xfdfPath}'.");
    }
}
