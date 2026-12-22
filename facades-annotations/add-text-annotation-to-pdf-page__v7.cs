// Add Open Text Annotation to PDF Page
//
// Demonstrates loading a PDF with PdfAnnotationEditor, creating a TextAnnotation on page 3, setting
// its Open flag to true, and saving the modified document.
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

        // Bind the PDF using PdfAnnotationEditor (Facades API)
        using (PdfAnnotationEditor editor = new PdfAnnotationEditor())
        {
            editor.BindPdf(inputPath);

            // Get page 3 (pages are 1‑based)
            Page page = editor.Document.Pages[3];

            // Define the annotation rectangle (coordinates in points)
            Rectangle rect = new Rectangle(100, 500, 300, 550);

            // Create a TextAnnotation on page 3
            TextAnnotation txtAnn = new TextAnnotation(page, rect)
            {
                Title    = "Note",
                Contents = "This is a text annotation.",
                Open     = true,          // Open flag set to true
                Name     = "NoteOnPage3"   // optional, helps identify the annotation
            };

            // Add the annotation to the page's annotation collection
            page.Annotations.Add(txtAnn);

            // Save the modified PDF
            editor.Save(outputPath);
        }

        Console.WriteLine($"Annotation added and saved to '{outputPath}'.");
    }
}
