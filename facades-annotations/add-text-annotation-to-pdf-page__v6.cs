// Create Text Annotation and Save PDF
//
// The example loads an existing PDF, creates a TextAnnotation on page 1 with the subject "Review",
// and saves the updated document using PdfAnnotationEditor.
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
        const string outputPath = "annotated.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // Load the PDF document
        Document doc = new Document(inputPath);

        // Define the annotation rectangle (lower‑left x, lower‑left y, upper‑right x, upper‑right y)
        Rectangle rect = new Rectangle(100, 500, 200, 550);

        // Create a text annotation on page 1 and set its properties
        TextAnnotation textAnn = new TextAnnotation(doc.Pages[1], rect)
        {
            Title = "Note",
            Subject = "Review",
            Contents = "Please review this section.",
            // Optional: make the annotation open when the PDF is opened
            Open = true
        };

        // Add the annotation to the page
        doc.Pages[1].Annotations.Add(textAnn);

        // Use PdfAnnotationEditor only for saving (bind to the Document instance)
        using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(doc);
            editor.Save(outputPath);
        }

        Console.WriteLine($"Annotated PDF saved to '{outputPath}'.");
    }
}
