// Import Annotations from FDF, Delete First Annotation, and Save PDF
//
// Shows how to import annotations from an FDF file into a PDF using PdfAnnotationEditor, remove the
// first annotation on page one, and save the modified document.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";
        const string fdfPath = "annotations.fdf";
        const string outputPath = "output.pdf";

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

        // Bind the PDF document.
        var editor = new PdfAnnotationEditor();
        editor.BindPdf(pdfPath);

        // Import annotations from the FDF file.
        editor.ImportAnnotationsFromFdf(fdfPath);

        // Delete the first annotation on page 1, if any exist.
        const int pageNumber = 1; // Aspose.Pdf uses 1‑based page numbers.
        Page page = editor.Document.Pages[pageNumber];
        if (page != null && page.Annotations.Count > 0)
        {
            Annotation first = page.Annotations[0];
            // DeleteAnnotation expects the annotation's Name, not the object itself.
            if (!string.IsNullOrEmpty(first.Name))
                editor.DeleteAnnotation(first.Name);
        }

        // Save the modified PDF.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Annotations imported, first annotation removed, saved to '{outputPath}'.");
    }
}
