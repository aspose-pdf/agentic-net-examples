// Flatten PDF Annotations and Disable CallEvents
//
// Loads a PDF, modifies the Open flag of a specific text annotation, disables
// Form.FlattenSettings.CallEvents, applies redactions, flattens the annotations, and saves the
// result.
//
// Aspose.PDF for .NET 26.12.0 example (Facades annotations), compile-tested before publishing.

using System;
using System.IO;
using Aspose.Pdf;
using Aspose.Pdf.Annotations;
using Aspose.Pdf.Facades;
using FlattenSettings = Aspose.Pdf.Forms.Form.FlattenSettings;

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

        // Load the PDF document
        using (var doc = new Document(inputPath))
        {
            // Bind the document to the annotation editor
            using (var editor = new PdfAnnotationEditor())
            {
                editor.BindPdf(doc);

                // Page numbers are 1‑based
                int pageNumber = 8;
                int annotationZeroBasedIndex = 2; // zero‑based index inside the page's annotation collection

                // Validate that the page exists
                if (pageNumber < 1 || pageNumber > editor.Document.Pages.Count)
                {
                    Console.Error.WriteLine($"Page {pageNumber} does not exist.");
                    return;
                }

                var page = editor.Document.Pages[pageNumber];

                // Annotations collection is also 1‑based, so we add 1 to the zero‑based index
                if (annotationZeroBasedIndex < 0 || annotationZeroBasedIndex >= page.Annotations.Count)
                {
                    Console.Error.WriteLine($"Annotation index {annotationZeroBasedIndex} out of range on page {pageNumber}.");
                    return;
                }

                // Retrieve the annotation
                var annotation = page.Annotations[annotationZeroBasedIndex + 1];

                // If the annotation is a TextAnnotation we can set its Open flag
                if (annotation is TextAnnotation textAnnot)
                {
                    textAnnot.Open = false;
                }
                else
                {
                    Console.WriteLine("Selected annotation is not a TextAnnotation; Open flag not applicable.");
                }

                // Prepare flatten settings: disable CallEvents and apply redactions
                var settings = new FlattenSettings
                {
                    CallEvents = false,
                    ApplyRedactions = true
                };

                // Flatten the annotations using the settings
                editor.FlatteningAnnotations(settings);

                // Save the modified PDF
                editor.Save(outputPath);
            }
        }

        Console.WriteLine($"PDF saved to '{outputPath}'.");
    }
}
