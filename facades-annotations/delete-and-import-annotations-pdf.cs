// Delete and Import PDF Annotations with PdfAnnotationEditor
//
// Demonstrates how to bind a PDF, delete a specific annotation by name, import new annotations from
// an XFDF file, and save the updated document using Aspose.Pdf.Facades.PdfAnnotationEditor.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPdf = "flyer.pdf";
        const string xfdfFile = "newLinks.xfdf";
        const string outputPdf = "FlyerUpdated.pdf";
        const string annotationToDelete = "Link2";

        // Verify required files exist
        if (!File.Exists(inputPdf))
        {
            Console.Error.WriteLine($"Input PDF not found: {inputPdf}");
            return;
        }
        if (!File.Exists(xfdfFile))
        {
            Console.Error.WriteLine($"XFDF file not found: {xfdfFile}");
            return;
        }

        // PdfAnnotationEditor does NOT implement IDisposable – do NOT wrap in using
        PdfAnnotationEditor editor = new PdfAnnotationEditor();

        // Bind the existing PDF document
        editor.BindPdf(inputPdf);

        // Delete the annotation with the specified name (if it exists)
        // DeleteAnnotation returns void, so we just invoke it
        editor.DeleteAnnotation(annotationToDelete);
        Console.WriteLine($"Requested deletion of annotation \"{annotationToDelete}\".");

        // Import new annotations from the XFDF file (method expects a string array)
        editor.ImportAnnotations(new[] { xfdfFile });
        Console.WriteLine($"Annotations imported from \"{xfdfFile}\".");

        // Save the updated PDF
        editor.Save(outputPdf);
        Console.WriteLine($"Updated PDF saved as \"{outputPdf}\".");
    }
}