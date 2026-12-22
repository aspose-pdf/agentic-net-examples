// Import XFDF Annotations, Delete a Specific Annotation, and Save PDF
//
// Demonstrates how to bind a PDF with PdfAnnotationEditor, import annotations from an XFDF file,
// remove a named annotation, and save the cleaned document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath    = "agenda_final.pdf";
        const string xfdfPath   = "agendaAdd.xfdf";
        const string outputPath = "AgendaCleanV2.pdf";

        // Verify input files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF not found: {xfdfPath}");
            return;
        }

        // PdfAnnotationEditor implements IDisposable – use using for deterministic cleanup
        using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
        {
            // Bind the source PDF document
            editor.BindPdf(pdfPath);

            // Import annotations from the XFDF file – ImportAnnotations expects a string[] of file paths
            editor.ImportAnnotations(new[] { xfdfPath });

            // Delete the annotation named "RadioButton5" – DeleteAnnotation expects a single annotation name (string)
            editor.DeleteAnnotation("RadioButton5");

            // Save the resulting PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Cleaned PDF saved to '{outputPath}'.");
    }
}
