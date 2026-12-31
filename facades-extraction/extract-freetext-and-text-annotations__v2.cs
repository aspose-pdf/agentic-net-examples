// Extract FreeText and Text Annotations from PDF Pages 1‑5
//
// Demonstrates how to use PdfAnnotationEditor to bind a PDF, access its Document object, and
// collect FreeText and Text annotations from the first five pages.
//
// Aspose.PDF for .NET 26.12.0 example (Facades extraction), compile-tested before publishing.

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Facades;
using Aspose.Pdf.Annotations;

// Helper class to keep the annotation together with the page it belongs to
class ExtractedAnnotation
{
    public Annotation Annotation { get; }
    public int PageNumber { get; }

    public ExtractedAnnotation(Annotation annotation, int pageNumber)
    {
        Annotation = annotation ?? throw new ArgumentNullException(nameof(annotation));
        PageNumber = pageNumber;
    }
}

class Program
{
    static void Main()
    {
        const string inputPath = "input.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Collection to store the extracted FreeText and Text annotations together with their page numbers
        List<ExtractedAnnotation> extractedAnnotations = new List<ExtractedAnnotation>();

        // PdfAnnotationEditor implements IDisposable – wrap it in a using block
        using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
        {
            // Bind the PDF file to the editor
            editor.BindPdf(inputPath);

            // Access the underlying Document to read annotations (PdfAnnotationEditor has no GetAnnotations method)
            Document doc = editor.Document;

            // Pages are 1‑based; iterate from page 1 to page 5 (or stop earlier if the document has fewer pages)
            int maxPage = Math.Min(5, doc.Pages.Count);
            for (int pageNumber = 1; pageNumber <= maxPage; pageNumber++)
            {
                // Retrieve annotations from the current page via the Document object
                var pageAnnotations = doc.Pages[pageNumber].Annotations;

                foreach (Annotation annotation in pageAnnotations)
                {
                    // Keep only FreeTextAnnotation and TextAnnotation instances
                    if (annotation is FreeTextAnnotation || annotation is TextAnnotation)
                    {
                        extractedAnnotations.Add(new ExtractedAnnotation(annotation, pageNumber));
                    }
                }
            }
        }

        // Output basic information about the extracted annotations
        Console.WriteLine($"Found {extractedAnnotations.Count} FreeText/Text annotations on pages 1‑5:");
        foreach (var item in extractedAnnotations)
        {
            Annotation annotation = item.Annotation;
            int pageNumber = item.PageNumber;
            string typeName = annotation.GetType().Name;
            // Both FreeTextAnnotation and TextAnnotation expose a Contents property
            string contents = (annotation as TextAnnotation)?.Contents ??
                              (annotation as FreeTextAnnotation)?.Contents ?? string.Empty;
            Console.WriteLine($"Page {pageNumber}: {typeName}, Contents = \"{contents}\"");
        }
    }
}
