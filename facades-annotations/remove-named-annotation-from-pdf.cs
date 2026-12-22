// Import XFDF Annotations, Delete Specific Annotation, and Save PDF
//
// This example shows how to bind a PDF with PdfAnnotationEditor, import annotations from an XFDF
// file, delete a specific annotation by its name, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        // Input files
        const string pdfPath   = "minutes.pdf";
        const string xfdfPath  = "minutes.xfdf";
        const string outputPdf = "UpdatedMinutes.pdf";

        // Verify that source files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF file not found: {pdfPath}");
            return;
        }
        if (!File.Exists(xfdfPath))
        {
            Console.Error.WriteLine($"XFDF file not found: {xfdfPath}");
            return;
        }

        // Create the annotation editor (does NOT implement IDisposable)
        PdfAnnotationEditor annotationEditor = new PdfAnnotationEditor();

        // Bind the PDF document to the editor
        annotationEditor.BindPdf(pdfPath);

        // Import annotations from the XFDF file.
        // ImportAnnotations expects a string array, so wrap the path accordingly.
        annotationEditor.ImportAnnotations(new[] { xfdfPath });

        // Delete the annotation named "Note5"
        annotationEditor.DeleteAnnotation("Note5");

        // Save the updated PDF
        annotationEditor.Save(outputPdf);

        Console.WriteLine($"Updated PDF saved to '{outputPdf}'.");
    }
}