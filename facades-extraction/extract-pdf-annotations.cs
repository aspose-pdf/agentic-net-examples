// Extract All Annotations from a PDF using PdfAnnotationEditor
//
// Demonstrates how to bind a PDF with PdfAnnotationEditor, extract all annotations across pages,
// and determine each annotation's page number.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string pdfPath = "input.pdf";

        if (!File.Exists(pdfPath))
        {
            Console.Error.WriteLine($"File not found: {pdfPath}");
            return;
        }

        // PdfAnnotationEditor does NOT implement IDisposable, manage its lifetime manually.
        var editor = new PdfAnnotationEditor();
        editor.BindPdf(pdfPath);

        // Get total page count from the bound document.
        int pageCount = editor.Document.Pages.Count;

        // Pass an empty array to request all annotation types (avoids CS8600 warning about null).
        var annotations = editor.ExtractAnnotations(1, pageCount, Array.Empty<AnnotationType>());

        Console.WriteLine($"Found {annotations.Count} annotations in '{pdfPath}'.");

        // The ExtractAnnotations method does not expose the page number.
        // Retrieve the page number by scanning the document pages.
        foreach (var ann in annotations)
        {
            int pageNumber = FindPageNumber(editor.Document, ann);
            Console.WriteLine($"Page {pageNumber}: {ann.AnnotationType}");
        }

        // Clean up.
        editor.Close();
    }

    // Helper that searches the document for the page that contains the given annotation instance.
    private static int FindPageNumber(Document doc, Annotation target)
    {
        for (int i = 1; i <= doc.Pages.Count; i++)
        {
            Page page = doc.Pages[i];
            foreach (Annotation ann in page.Annotations)
            {
                if (ReferenceEquals(ann, target))
                    return i; // pages are 1‑based
            }
        }
        return -1; // not found (should not happen)
    }
}
