// Update Annotation Modified Date Using PdfAnnotationEditor
//
// Demonstrates how to bind a PDF with PdfAnnotationEditor, locate a specific markup annotation on a
// given page, set its Modified date to the current time, and save the updated document.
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
        const int pageNumber = 5;          // 1‑based page number
        const int targetIndex = 3;         // zero‑based annotation index on the page

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Bind the PDF to the annotation editor.
        using (var annotEditor = new PdfAnnotationEditor())
        {
            annotEditor.BindPdf(inputPath);

            // Retrieve the requested page (pages collection is 1‑based).
            if (annotEditor.Document.Pages.Count < pageNumber)
            {
                Console.Error.WriteLine($"Page {pageNumber} does not exist in the document.");
                return;
            }
            Page page = annotEditor.Document.Pages[pageNumber];

            // Validate the annotation index.
            if (page.Annotations == null || page.Annotations.Count <= targetIndex)
            {
                Console.Error.WriteLine($"Annotation index {targetIndex} does not exist on page {pageNumber}.");
                return;
            }

            // Get the annotation and, if it is a markup annotation, update its Modified date.
            Annotation annotation = page.Annotations[targetIndex];
            if (annotation is MarkupAnnotation markup)
            {
                markup.Modified = DateTime.Now; // Correct property for modification date.
            }
            else
            {
                Console.Error.WriteLine("The selected annotation is not a markup annotation; cannot set Modified date.");
                return;
            }

            // Save the updated PDF.
            annotEditor.Save(outputPath);
        }

        Console.WriteLine($"Annotation updated and PDF saved to '{outputPath}'.");
    }
}
