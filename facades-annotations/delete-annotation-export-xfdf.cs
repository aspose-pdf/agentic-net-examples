// Delete a Named Annotation and Export Remaining Annotations to XFDF
//
// Demonstrates binding a PDF with PdfAnnotationEditor, removing an annotation by its name, and
// exporting the remaining annotations (from page 1) to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "invoice.pdf";
        const string xfdfPath = "single.xfdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // Create the annotation editor (it does not implement IDisposable)
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the PDF document to the editor
        editor.BindPdf(pdfPath);

        // Delete the annotation named "Signature1" (applies to all pages)
        editor.DeleteAnnotation("Signature1");

        // Export the remaining annotations (all types) from page 1 to an XFDF file.
        // Use ExportAnnotationsToXfdf which writes all annotations to the stream.
        using (FileStream xfdfStream = File.Create(xfdfPath))
        {
            // Export all annotations; the editor is already bound to the PDF.
            editor.ExportAnnotationsToXfdf(xfdfStream);
        }

        // Close the editor (optional but good practice)
        editor.Close();

        Console.WriteLine($"Remaining annotations exported to '{xfdfPath}'.");
    }
}
