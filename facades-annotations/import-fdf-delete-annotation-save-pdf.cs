// Import FDF Annotations and Remove a Specific PDF Annotation
//
// The example demonstrates binding a PDF with PdfAnnotationEditor, importing annotations from an
// FDF file via the Form facade, deleting the second annotation on page three, and saving the
// modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath   = "input.pdf";   // source PDF
        const string fdfPath   = "annotations.fdf"; // FDF file containing annotations
        const string outputPdf = "output.pdf";   // result PDF

        // Verify that source files exist
        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"PDF not found: {pdfPath}");
            return;
        }
        if (!File.Exists(fdfPath))
        {
            Console.Error.WriteLine($"FDF not found: {fdfPath}");
            return;
        }

        try
        {
            // Create the annotation editor and bind the existing PDF document
            var editor = new PdfAnnotationEditor();
            editor.BindPdf(pdfPath);

            // Import FDF annotations – this functionality lives on the Form facade, not on PdfAnnotationEditor
            using (var formFacade = new Form(editor.Document))
            {
                using (var fdfStream = File.OpenRead(fdfPath))
                {
                    formFacade.ImportFdf(fdfStream);
                }
            }

            // Delete the annotation with index 1 (zero‑based) on page 3 (1‑based page numbering).
            // AnnotationCollection uses 1‑based indexing, so we delete the second annotation (index + 1).
            var page = editor.Document.Pages[3]; // page numbers are 1‑based
            if (page != null && page.Annotations != null && page.Annotations.Count > 1)
            {
                page.Annotations.Delete(2); // delete annotation at position 2 (zero‑based index 1)
            }

            // Save the modified PDF
            editor.Save(outputPdf);
            editor.Close();

            Console.WriteLine($"PDF saved with modifications to '{outputPdf}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
