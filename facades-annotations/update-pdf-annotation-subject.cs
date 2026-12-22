// Update Annotation Subject Using PdfAnnotationEditor
//
// Demonstrates loading a PDF with PdfAnnotationEditor, accessing a markup annotation on a specific
// page, updating its Subject property, and saving the modified PDF.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does NOT implement IDisposable in older versions, so we use explicit Close().
        var editor = new PdfAnnotationEditor();
        editor.BindPdf(inputPath);

        // Page numbers are 1‑based in Aspose.Pdf.Facades.
        int pageNumber = 2;
        int annotationIndex = 1; // zero‑based index within the page's Annotations collection.

        // Access the page through the underlying Document.
        Page page = editor.Document.Pages[pageNumber];
        if (page == null)
        {
            Console.Error.WriteLine($"Page {pageNumber} does not exist.");
            editor.Close();
            return;
        }

        if (page.Annotations == null || page.Annotations.Count <= annotationIndex)
        {
            Console.Error.WriteLine($"Annotation index {annotationIndex} does not exist on page {pageNumber}.");
            editor.Close();
            return;
        }

        // Modify the selected annotation.
        Annotation annotation = page.Annotations[annotationIndex];
        if (annotation is MarkupAnnotation markup)
        {
            // Subject is defined on MarkupAnnotation, not on the base Annotation class.
            markup.Subject = "Updated";
        }
        else
        {
            Console.Error.WriteLine("Selected annotation is not a markup annotation and cannot have a Subject.");
            editor.Close();
            return;
        }

        // Save the updated PDF.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Annotation updated and saved to '{outputPath}'.");
    }
}
