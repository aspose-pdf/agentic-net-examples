// Delete All Annotations and Add a Text Annotation
//
// The example shows how to bind a PDF with PdfAnnotationEditor, remove all existing annotations,
// create a new TextAnnotation on the first page, and save the updated document.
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

        try
        {
            // Bind the PDF to the annotation editor.
            var editor = new PdfAnnotationEditor();
            editor.BindPdf(inputPath);

            // Remove all existing annotations.
            editor.DeleteAnnotations(); // correct method name

            // Get the first page (pages are 1‑based).
            Page page = editor.Document.Pages[1];

            // Define the rectangle for the new annotation.
            var rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

            // Create a new text annotation using the (Page, Rectangle) constructor.
            var newAnno = new TextAnnotation(page, rect)
            {
                Subject = "New"
            };

            // Add the annotation to the page.
            page.Annotations.Add(newAnno);

            // Save the modified PDF.
            editor.Save(outputPath);
            editor.Close();

            Console.WriteLine($"PDF saved with new annotation to '{outputPath}'.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
