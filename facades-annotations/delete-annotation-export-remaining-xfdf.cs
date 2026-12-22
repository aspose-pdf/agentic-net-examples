// Delete Specific Annotation and Export Remaining to XFDF
//
// Shows how to bind a PDF with PdfAnnotationEditor, delete an annotation by its name, and export
// the remaining annotations from pages 1‑3 to an XFDF file.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations; // for AnnotationType

class Program
{
    static void Main()
    {
        const string pdfPath = "presentation_v1.pdf";
        const string outputXfdf = "remaining.xfdf";
        const string annotationName = "Arrow1";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }

        try
        {
            // Bind the PDF, delete the specified annotation, and export the rest.
            using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
            {
                // Bind the source PDF
                editor.BindPdf(pdfPath);

                // Delete the annotation named "Arrow1"
                editor.DeleteAnnotation(annotationName);

                // Export remaining annotations from pages 1‑3 to XFDF.
                // ExportAnnotationsXfdf is the correct method; passing null for the types array
                // means "export all annotation types".
                using (FileStream xfdfStream = File.Create(outputXfdf))
                {
                    editor.ExportAnnotationsXfdf(xfdfStream, 1, 3, (AnnotationType[])null);
                }
            }

            Console.WriteLine($"Remaining annotations exported to '{outputXfdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
