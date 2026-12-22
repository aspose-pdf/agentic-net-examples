// Export Highlight and Underline Annotations to XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor and export only Highlight and Underline
// annotations from pages 5‑10 into an XFDF file.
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
        const string inputPdf = "presentation.pdf";
        const string outputXfdf = "highlights.xfdf";

        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"File not found: {inputPdf}");
            return;
        }

        // Create the annotation editor (does not implement IDisposable)
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the PDF document to the editor
        editor.BindPdf(inputPdf);

        // Export only Highlight and Underline annotations from pages 5‑10.
        // The ExportAnnotationsXfdf overload in recent Aspose.PDF versions expects a Stream
        // for the output and a string[] for the annotation type names.
        using (FileStream xfdfStream = File.Create(outputXfdf))
        {
            editor.ExportAnnotationsXfdf(
                xfdfStream,               // output stream
                5,                        // start page (inclusive)
                10,                       // end page (inclusive)
                new[] { "Highlight", "Underline" } // annotation type names
            );
        }

        Console.WriteLine($"Exported highlight and underline annotations to '{outputXfdf}'.");
    }
}
