// Delete Specific Annotation and Export Remaining Annotations to XFDF
//
// Demonstrates how to bind a PDF, remove a named annotation, and export the remaining annotations
// from selected pages to an XFDF file using PdfAnnotationEditor.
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
        const string pdfPath = "contract_update.pdf";
        const string xfdfPath = "remaining4.xfdf";
        const string annotationToDelete = "Stamp4";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }

        // PdfAnnotationEditor does NOT implement IDisposable, so do NOT wrap it in a using block.
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the source PDF.
        editor.BindPdf(pdfPath);

        // Delete the annotation named "Stamp4" (if it exists).
        // This removes the annotation from all pages where it is present.
        editor.DeleteAnnotation(annotationToDelete);

        // Export the remaining annotations from pages 1 through 3 to an XFDF file.
        // Use the correct ExportAnnotationsXfdf overload (the ExportAnnotations method does not exist).
        using (FileStream xfdfStream = File.Create(xfdfPath))
        {
            // Passing null for the annotation types exports all annotation types.
            editor.ExportAnnotationsXfdf(xfdfStream, 1, 3, (AnnotationType[])null);
        }

        // Save changes (if any) and release resources.
        editor.Save(pdfPath); // optional – saves the PDF after deletion; can be omitted if only XFDF export is needed.
        editor.Close();

        Console.WriteLine($"Annotations exported to '{xfdfPath}'.");
    }
}
