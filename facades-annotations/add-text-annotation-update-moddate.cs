// Add Text Annotation to PDF Page 4
//
// Demonstrates loading a PDF with PdfAnnotationEditor, creating a TextAnnotation on page 4,
// updating the document's Modified date, and saving the result.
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
        const string inputPath = "input.pdf";
        const string outputPath = "output.pdf";

        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"File not found: {inputPath}");
            return;
        }

        // PdfAnnotationEditor does not expose a CreateTextAnnotation method.
        // Use the Document API to create the annotation and add it to the desired page.
        var editor = new PdfAnnotationEditor();
        editor.BindPdf(inputPath);

        // Page numbers are 1‑based. Ensure the document has at least 4 pages.
        if (editor.Document.Pages.Count < 4)
        {
            Console.Error.WriteLine("The PDF does not contain page 4.");
            editor.Close();
            return;
        }

        // Define the annotation rectangle (coordinates in points).
        var rect = new Aspose.Pdf.Rectangle(100, 500, 300, 550);

        // Create the TextAnnotation and configure its properties.
        var textAnnotation = new TextAnnotation(editor.Document.Pages[4], rect)
        {
            Contents = "Sample annotation text",
            Title = "Note",
            Name = "Note1",
            Open = false,
            Icon = TextIcon.Note
        };

        // Add the annotation to page 4.
        editor.Document.Pages[4].Annotations.Add(textAnnotation);

        // Set the document's Modified date to the current date/time.
        editor.Document.Info.ModDate = DateTime.Now;

        // Save the updated PDF.
        editor.Save(outputPath);
        editor.Close();

        Console.WriteLine($"Annotation added and saved to '{outputPath}'.");
    }
}
